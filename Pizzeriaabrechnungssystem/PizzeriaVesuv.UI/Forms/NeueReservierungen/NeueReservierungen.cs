using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Pizzeriaabrechnungssystem.Forms;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.BuisnesLogic;
using PizzeriaVesuv.BuisnesLogic.Services;
using PizzeriaVesuv.Models.Models_BuisnesLogic;


namespace Pizzeriaabrechnungssystem
{
	public partial class NeueReservierungen : UserControl
	{
		private readonly ReservierungService _reservierungService;
		private readonly GastService _gastService;
		public NeueReservierungen()
		{
			_reservierungService = new ReservierungService();
			_gastService = new GastService();
			InitializeComponent();
		}

		private void btnReservierungenNeu_Click(object sender, EventArgs e)
		{
			Main main = this.FindForm() as Main;

			if (main != null)
			{
				main.LoadControl(new ReservierungAdd());
			}
		}

		private void dgvReservierungen_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{

		}

		private void NeueReservierungen_Load(object sender, EventArgs e)
		{

			dgvReservierungen.Font = new Font("MS Reference Sans Serif", 11.25F);
			dgvReservierungen.MultiSelect = false;
			dgvReservierungen.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dgvReservierungen.AllowUserToResizeRows = false;



			try
			{
				dgvReservierungen.AutoGenerateColumns = false; // Verhindert doppelte Auto-Spalten

				// Spalten mit DataPropertyName hinzufügen
				var colID = new DataGridViewTextBoxColumn();
				colID.HeaderText = "ID";
				colID.Name = "ID";
				colID.DataPropertyName = "ID"; 
				colID.Width = 78;
				dgvReservierungen.Columns.Add(colID);

				var colGast = new DataGridViewTextBoxColumn();
				colGast.HeaderText = "Gast";
				colGast.Name = "Gast";
				colGast.DataPropertyName = "Gast"; 
				colGast.Width = 237;
				dgvReservierungen.Columns.Add(colGast);

				var colStatus = new DataGridViewTextBoxColumn();
				colStatus.HeaderText = "Status";
				colStatus.Name = "Status";
				colStatus.DataPropertyName = "Status";
				colStatus.Width = 112;
				dgvReservierungen.Columns.Add(colStatus);

				var colDatum = new DataGridViewTextBoxColumn();
				colDatum.HeaderText = "Datum";
				colDatum.Name = "Datum";
				colDatum.DataPropertyName = "Datum";
				colDatum.Width = 162;
				dgvReservierungen.Columns.Add(colDatum);
				
				var colSlot = new DataGridViewTextBoxColumn();
				colSlot.HeaderText = "Slot";
				colSlot.Name = "Slot";
				colSlot.DataPropertyName = "Slot";
				colSlot.Width = 128;
				dgvReservierungen.Columns.Add(colSlot);
				
				var colTisch = new DataGridViewTextBoxColumn();
				colTisch.HeaderText = "Tisch";
				colTisch.Name = "Tisch";
				colTisch.DataPropertyName = "Tisch";
				colTisch.Width = 123;
				dgvReservierungen.Columns.Add(colTisch);
				
				var colPersonenanzahl = new DataGridViewTextBoxColumn();
				colPersonenanzahl.HeaderText = "Personenanzahl";
				colPersonenanzahl.Name = "Personenanzahl";
				colPersonenanzahl.DataPropertyName = "Personenanzahl";
				colPersonenanzahl.Width = 159;
				dgvReservierungen.Columns.Add(colPersonenanzahl);

				// DataSource danach setzen
				dgvReservierungen.DataSource = _reservierungService.GetReservierungByCurrentDate().Select(r => new
				{
					ID = r.Reservierungsid,
					Gast = _gastService.GetVorAndNachnameById(r.Gastid),
					Status = r.Status,
					Datum = r.Datum,
					Slot = r.Slot,
					Tisch = r.TischNr,
					Personenanzahl = r.Personenanzahl
				}).ToList();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
			} 
		}

		private void btnReservStatus_Click(object sender, EventArgs e)
		{
			if (dgvReservierungen.SelectedRows.Count == 0)
			{
				MessageBox.Show("Bitte wählen Sie eine Reservierung aus.");
				return;
			}


			DataGridViewRow row = dgvReservierungen.SelectedRows[0];


			string id = row.Cells["ID"].Value?.ToString();
			string datum = row.Cells["Datum"].Value?.ToString();
			string status = row.Cells["Status"].Value?.ToString();
			string slot = row.Cells["Slot"].Value?.ToString();
			string tisch = row.Cells["Tisch"].Value?.ToString();
			string personenanzahl = row.Cells["Personenanzahl"].Value?.ToString();
			
			Reservierung resservierung = _reservierungService.GetReservierungById((int)row.Cells["ID"].Value);
			int gastid = resservierung.Gastid;

			Main main = this.FindForm() as Main;
			if (main != null)
			{
				main.LoadControl(new ReservierungBearbeiten(id, gastid, datum, status,  slot, tisch, personenanzahl));
			}
		}

		private void btnEinchecken_Click(object sender, EventArgs e)
		{
			if (dgvReservierungen.SelectedRows.Count == 0)
			{
				MessageBox.Show("Bitte eine Reservierung auswählen.");
				return;
			}

			// ID aus der Zeile lesen, dann echtes Objekt per Service holen
			int reservierungId = (int)dgvReservierungen.SelectedRows[0].Cells["ID"].Value;
			Reservierung reservierung = _reservierungService.GetReservierungById(reservierungId);

			var eingabe = new CheckInEingabe
			{
				TischNr        = reservierung.TischNr,
				ReservierungId = reservierung.Reservierungsid,
				GastId         = reservierung.Gastid,
				GastName       = _gastService.GetVorAndNachnameById(reservierung.Gastid),
				Personenanzahl = reservierung.Personenanzahl,
				Datum          = reservierung.Datum,
				Slot           = reservierung.Slot
			};

			_reservierungService.StatusbetsätigtReservierung(reservierungId);

            var main = this.FindForm() as Main;
			if (main != null)
			{
				main.LoadControl(new CheckInDialog(eingabe));
			}	
			
		}
	}
}

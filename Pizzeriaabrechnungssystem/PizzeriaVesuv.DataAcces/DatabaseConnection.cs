using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;

namespace PizzeriaVesuv.DataAcces
{
    public class DatabaseConnection
    {
        // Verbindungsstring zur MySQL-abrechnungssystem-Datenbank
        private readonly string _connectionString;
        private MySqlConnection _connection;

        public DatabaseConnection()
        {
            _connectionString = "Server=localhost; Database=abrechnungssystem; User ID=root; Password=root;";
        }
        
        // Zentrale Methode für ALLE Repositories
        public DataTable ExecuteQuery(string sql)
        {
            using (var conn = new MySqlConnection(_connectionString))
                {
                DataTable table = new DataTable();
                using (var adapter = new MySqlDataAdapter(sql, conn))
                    {
                    adapter.Fill(table);
                    }
                return table;
                }
        }
        
        // Für INSERT/UPDATE/DELETE
        public void ExecuteNonQuery(string sql)
        {
            using (var conn = new MySqlConnection(_connectionString))
            using (var cmd = new MySqlCommand(sql, conn))
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Für INSERT/UPDATE/DELETE mit Parametern
        public int ExecuteNonQuery(string sql, MySqlParameter[] parameters)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                using (var command = new MySqlCommand(sql, connection))
                {
                    command.Parameters.AddRange(parameters);
                    connection.Open();
                    return command.ExecuteNonQuery();
                }
            }

        }
        // Für SELECT mit Parametern
        public DataTable ExecuteQuery(string sql, MySqlParameter[] parameters)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                DataTable table = new DataTable();
                using (var command = new MySqlCommand(sql, connection))
                {

                    command.Parameters.AddRange(parameters);
                    using (var adapter = new MySqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                        return table;
                    }
                }
            }

        }

    }
}

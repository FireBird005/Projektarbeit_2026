# Pizzeria Vesuv Reservierungs- & Abrechnungssystem

Ein C#-basiertes Desktop-Anwendungssystem zur Verwaltung von Reservierungen, Bestellungen, Abrechnungen und Umsatzanalysen fürr die Pizzeria Vesuv.  
Entwickelt als Schulprojekt (Januar - März 2026).

---

## Inhaltsverzeichnis

- [Voraussetzungen](#voraussetzungen)
- [Datenbankinitialisierung](#datenbankinitialisierung)
- [Erster-Login](#erster-login)
- [Slot-System](#slot-system)
- [Projektarchitektur](#projektarchitektur)
- [Hinweise und Bekannte Einschränkungen](#hinweise-und-bekannte-einschränkungen)

---

## Voraussetzungen

| Komponente | Version / Hinweis |
|---|---|
| **.NET Framework** | 4.7.2 |
| **IDE** | JetBrains Rider **oder** Visual Studio 2019 |
| **MySQL Server** | z. B. via [MySQL Workbench](https://www.mysql.com/products/workbench/) |
| **MySQL Connector/NET** | NuGet-Paket: `MySql.Data` |

> Das Projekt wurde mit **JetBrains Rider** sowie **Visual Studio 2019** entwickelt und ist mit beiden IDEs kompatibel.

---

## Datenbankinitialisierung

Vor der **erstmaligen Ausführung** muss die Datenbank initialisiert werden.

### Schritt 1 “ Pflichtscript ausführen

Öffne MySQL Workbench (oder einen anderen MySQL-Client) und führe folgendes Script aus:

```
Projektarbeit.sql
```

Dieses Script erledigt folgendes:
- Erstellt die vollstÃ¤ndige Datenbankstruktur (alle Tabellen, Constraints, Fremdschlüssel)
- Legt einen **Admin-Benutzer** für den erstmaligen Login an
- Legt einen **anonymen Gast** an (für Walk-through-Gäste, die ihren Namen nicht angeben möchten)

### Schritt 2 Optionales Stammdaten-Script (empfohlen für Tests)

Optional kann zusätzlich folgendes Script ausgeführt werden:

```
Stamdaten.sql
```

Dieses Script befüllt die Datenbank mit Beispiel-Stammdaten:
- Einige **Mitarbeiter**
- **Tische**
- Eine **Speisekarte**

> Das Stammdaten-Script setzt eine erfolgreich initialisierte Datenbank voraus (Schritt 1 muss zuerst ausgeführt werden).

---

##  Erster-Login

Nach der Datenbankinitialisierung kann die Anwendung gestartet und mit folgenden Zugangsdaten angemeldet werden:

| Feld         | Wert               |
|--------------|--------------------|
| Benutzername | `admin`            |
| Passwort     | `Admin@Vesuv2026`  |

---

## Slot-System

Das Programm arbeitet **nicht mit direkten Uhrzeiten**, sondern mit einem **4-Slot-System**. Der aktive Slot wird automatisch anhand der aktuellen Uhrzeit bestimmt.

| Slot | Zeitraum     |
|------|--------------|
| 1    | 10:00-13:00  |
| 2    | 13:00-16:00  |
| 3    | 16:00-19:00  |
| 4    | 19:00-22:00  |

>  **Für Testzwecke:** Die automatische Slot-Auswahl kann in den **Einstellungen** temporär manuell Überschrieben werden.

---

## Projektarchitektur

Das Projekt ist in **5 Layer** aufgeteilt und folgt einer strikten Schichtenarchitektur:

```
Benutzer
	UI (Windows Forms)
        Business Logic (Services & Validators)
             Data Access (Repositories)
                    Entity (Datenmodelle)
                          MySQL-Datenbank
```

### Schichtenübersicht

| # | Layer | Projekt | Aufgabe |
|---|-------|---------|---------|
| 1 | **Data Access** | `PizzeriaVesuv.DataAccess` | SQL-Befehle, Datenbankzugriff, Entity-Mapping |
| 2 | **Entity** | `PizzeriaVesuv.Entities` | Datenmodelle (nur Properties, keine Logik) |
| 3 | **Models** | (innerhalb DataAccess `/Models`) | JOIN-Klassen, Analysemodelle |
| 4 | **Business Logic** | `PizzeriaVesuv.BusinessLogic` | Validierung, Berechnungen, Geschäftsregeln |
| 5 | **UI** | `PizzeriaVesuv.UI` | Anzeige, Benutzereingaben, Formularsteuerung |

### Projektreferenzen

```
Entities          (keine Abhängigkeiten)
DataAccess        Entities
BusinessLogic     Entities, DataAccess
UI                Entities, DataAccess, BusinessLogic
```

### Goldene Regeln

| Schicht       | Darf                                        | Darf NICHT                              |
|---------------|---------------------------------------------|-----------------------------------------|
| Entities      | Properties definieren                       | Logik, SQL, UI-Elemente                 |
| DataAccess    | SQL ausführen, Entities zurückgeben         | Validierung, MessageBox, Geschäftslogik |
| BusinessLogic | Validieren, Repositories aufrufen           | SQL, MessageBox                         |
| UI            | Anzeigen, Services aufrufen, MessageBox     | SQL, Geschäftslogik                     |

---

## Hinweise und Bekannte Einschränkungen

### Reservierungen (V1)
> Eine Reservierung **muss** zwingend für ein **zukünftiges Datum** und/oder einen **zukünftigen Slot** erstellt werden.  
> In der aktuellen Version (V1) kann eine Reservierung für vergangene Zeitslots zu **Fehlern im Tagesbetrieb** führen. Diese Einschränkung sollte bei normaler Benutzung keinen effekt haben.
> 
### Soft Delete
Entitäten werden nicht aus der Datenbank gelöscht, sondern über ein **Löschkennzeichen** (`loeschkennzeichen = true`) als inaktiv markiert.

---

## Funktionsumfang

- Reservierungsverwaltung (Gast, Datum, Slot, Tisch)
- Bestellungsverwaltung (Speisen, Preise, Bestellpositionen)
- Stammdatenverwaltung (CRUD für alle Entitäten)
- Soft Delete mit Löschkennzeichen
- Umsatzanalysen (nach Gast / Mitarbeiter / Tisch / Zeitraum)
- Login mit Passwortschutz
- Eingabevalidierung & Plausibilitätsprüfungen
- Anonymer Gast für Walk-through-Besucher

---

*Pizzeria Vesuv Schulprojekt 2026*
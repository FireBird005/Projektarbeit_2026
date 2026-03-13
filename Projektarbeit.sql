-- Schema Erstellen
CREATE DATABASE IF NOT EXISTS abrechnungssystem;
USE abrechnungssystem;

-- ============================================================
-- Table Erstellen
-- ============================================================

-- Table Gast
Create TABLE IF NOT EXISTS gast (
	gastid INT AUTO_INCREMENT PRIMARY KEY,
    vorname VARCHAR(50) NOT NULL,
    nachname VARCHAR(50) NOT NULL,
    telefon VARCHAR(50) NOT NULL,
    loeschkennzeichen bool DEFAULT FALSE
    );
    
-- Table Mitarbeiter 
CREATE TABLE IF NOT EXISTS mitarbeiter (
	personalnr INT AUTO_INCREMENT PRIMARY KEY,
    vorname VARCHAR(50) NOT NULL,
    nachname VARCHAR(50) NOT NULL,
    bereich VARCHAR(50) NOT NULL,
    loeschkennzeichen bool DEFAULT FALSE
);
    
-- Table Tisch
CREATE TABLE IF NOT EXISTS tisch (
	tischnr INT AUTO_INCREMENT PRIMARY KEY,
	plaetze int NOT NULL,
	lage VARCHAR(50) NOT NULL,
	loeschkennzeichen bool DEFAULT FALSE
);
        
-- Table Speise
CREATE TABLE IF NOT EXISTS speise (
	speiseid INT AUTO_INCREMENT PRIMARY KEY,
	bezeichnung VARCHAR(50) NOT NULL,
	beschreibung VARCHAR(500),
    kategorie VARCHAR(50),
	preis DECIMAL(10,2) NOT NULL,
	loeschkennzeichen bool DEFAULT FALSE
);
         
-- Table Reservierung
CREATE TABLE IF NOT EXISTS reservierung (
	reservierungsid INT AUTO_INCREMENT PRIMARY KEY,
    datum DATE NOT NULL,
    slot INT NOT NULL,
    personenanzahl INT NOT NULL,
    reservierungsstatus VARCHAR(50) NOT NULL  DEFAULT 'Offen',
    gastid INT NOT NULL,
    tischnr INT NOT NULL,
    
    -- Foreign Keys
    FOREIGN KEY (gastid) REFERENCES gast(gastid),
    FOREIGN KEY (tischnr) REFERENCES tisch(tischnr),

    -- Constraint
    CONSTRAINT ck_slot_reservierung CHECK (slot BETWEEN 1 AND 4),
	CONSTRAINT ck_status CHECK (reservierungsstatus IN ('Offen', 'Bestätigt', 'Storniert'))
    
);

-- Table Tischbelegung
CREATE TABLE IF NOT EXISTS tischbelegung (
	belegungid INT AUTO_INCREMENT PRIMARY KEY,
	datum DATE NOT NULL,
	slot INT NOT NULL,
	personenanzahl INT NOT NULL,
    tischnr INT NOT NULL,
    gastid INT NOT NULL,
    personalnr INT NOT NULL,
    reservierungid INT,
    
    -- Foreign Keys
	FOREIGN KEY (tischnr) REFERENCES tisch(tischnr),
	FOREIGN KEY (gastid) REFERENCES gast(gastid),
	FOREIGN KEY (personalnr) REFERENCES mitarbeiter(personalnr),
	FOREIGN KEY (reservierungid) REFERENCES reservierung(reservierungsid),
    
    -- Constraint
    CONSTRAINT uk_tischbelegung UNIQUE (tischnr, datum, slot)
);

-- Table Bestellung
CREATE TABLE IF NOT EXISTS bestellung (
	bestellungsid INT AUTO_INCREMENT PRIMARY KEY,
	zeitpunkt DATETIME DEFAULT CURRENT_TIMESTAMP NOT NULL,
    belegungid INT NOT NULL,
    personalnr INT NOT NULL,
    
    -- Foreign Keys
	FOREIGN KEY (belegungid) REFERENCES tischbelegung(belegungid),
	FOREIGN KEY (personalnr) REFERENCES mitarbeiter(personalnr)
);

-- Table Bestellposition
CREATE TABLE IF NOT EXISTS bestellposition (
	bestellposid INT AUTO_INCREMENT PRIMARY KEY,
    menge INT NOT NULL,
    einzelpreis DECIMAL(10,2) NOT NULL,
    bestellungid INT NOT NULL,
    speiseid INT NOT NULL,
    
    -- Foreign Keys
    FOREIGN KEY (bestellungid) REFERENCES bestellung(bestellungsid),
    FOREIGN KEY (speiseid) REFERENCES speise(speiseid),
   
	-- Constraint
    CONSTRAINT ck_menge CHECK (menge > 0)
);

-- Table Rechnung
CREATE TABLE IF NOT EXISTS rechnung (
	rechnungid INT AUTO_INCREMENT PRIMARY KEY,
    rechnungsdatum DATETIME NOT NULL,
    gesamtbetrag DECIMAL(10,2) NOT NULL,
    belegungid INT NOT NULL,
    
    -- Foreign Keys
    FOREIGN KEY (belegungid) REFERENCES tischbelegung(belegungid),
	-- Constraint
    CONSTRAINT uk_rechnung_belegung UNIQUE (belegungid)
);

-- Table Benutzer
CREATE TABLE IF NOT EXISTS benutzer (
	benutzerid INT AUTO_INCREMENT PRIMARY KEY,
    benutzername VARCHAR(50) NOT NULL,
    passworthash VARCHAR(255) NOT NULL,
    aktiv BOOL  DEFAULT TRUE,
    personalnr INT,
    
    -- Foreign Keys
    FOREIGN KEY (personalnr) REFERENCES mitarbeiter(personalnr)
);

-- ============================================================
-- Insert Pflicht Stamdaten
-- ============================================================

-- Insert Admin
INSERT INTO benutzer (benutzername, passworthash, aktiv, personalnr) VALUES
    ('admin', UPPER(SHA2('Admin@Vesuv2026', 256)), TRUE, NULL);

-- Insert Empty Gast
INSERT INTO gast (vorname, nachname, telefon) VALUES
('Anonym', '0Anonym', '0')

        

    
    
    
    
        
    

CREATE DATABASE BookShopDB;

USE BookShopDB;

CREATE TABLE Produkt_Typ (
	Id BIGINT IDENTITY(1,1) PRIMARY KEY,
	Name NVARCHAR(64) NOT NULL
	);
	
CREATE TABLE Produkt (
	Id BIGINT IDENTITY(1,1) PRIMARY KEY,
	Name NVARCHAR(64) NOT NULL,
	Preis DECIMAL(10,2) NOT NULL,
	Beschreibung NVARCHAR(256) NULL,
	ImgUrl NVARCHAR(256) NULL,
	TypId BIGINT NOT NULL,

	CONSTRAINT FK_Produkt_PT FOREIGN KEY (TypId) REFERENCES Produkt_Typ(Id),
    CONSTRAINT CH_Produkt_Preis CHECK (Preis >= 0)
);

CREATE TABLE Kunde (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    Benutzername NVARCHAR(64) NOT NULL,
    PasswordHash NVARCHAR(64) NOT NULL,
    IstAdmin BIT NOT NULL DEFAULT 0,
    Email NVARCHAR(64) NOT NULL,
    Addresse NVARCHAR(128) NOT NULL,
    Telefonnummer NVARCHAR(64) NULL,

    CONSTRAINT UQ_Benutzername UNIQUE (Benutzername),
    CONSTRAINT UQ_Email UNIQUE (Email)
);

CREATE TABLE Bestellung (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    Bestelldatum DATETIME NOT NULL DEFAULT GETDATE(),
    KundeId BIGINT NOT NULL,
    Lieferadresse NVARCHAR(128) NOT NULL,
    Gesamtsumme DECIMAL(10,2) NOT NULL DEFAULT 0,

    CONSTRAINT FK_Bestellung FOREIGN KEY (KundeId) REFERENCES Kunde(Id),
    CONSTRAINT CH_Bestellung_Total CHECK (Gesamtsumme >= 0)
);
CREATE TABLE  Bestelldetails (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    BestellId BIGINT NOT NULL,
    ProduktId BIGINT NOT NULL,
    Menge INT NOT NULL,
    Preis DECIMAL(10,2) NOT NULL,

    CONSTRAINT FK_Bestelldetails_Order FOREIGN KEY (BestellId) REFERENCES Bestellung(Id),
    CONSTRAINT FK_Bestelldetails_Produkt FOREIGN KEY (ProduktId) REFERENCES Produkt(Id),
    CONSTRAINT CHK_Bestelldetails_Menge CHECK (Menge > 0),
    CONSTRAINT CHK_OrderDetail_Price CHECK (Preis>= 0)
);
-- -------------------TESDATEN------------------------
INSERT INTO Produkt_Typ (Name) VALUES
('Programmierung'),
('Datenbank'),
('Web'),
('Roman'),
('Fantasy');

INSERT INTO Produkt (Name, Preis, Beschreibung, ImgUrl, TypId) VALUES
('C# Basics', 29.99, 'C# Einführung', '/img/csharp.jpg', 1),
('Advanced C#', 39.99, 'Fortgeschrittene Themen', '/img/csharp2.jpg', 1),
('SQL Grundlagen', 24.99, 'SQL lernen', '/img/sql.jpg', 2),
('SQL Advanced', 34.99, 'Stored Procedures', '/img/sql2.jpg', 2),
('ASP.NET Core', 44.99, 'Webentwicklung', '/img/asp.jpg', 3),
('HTML & CSS', 19.99, 'Frontend Basics', '/img/html.jpg', 3),
('JavaScript Basics', 22.99, 'JS Einstieg', '/img/js.jpg', 3),
('React Guide', 39.99, 'React lernen', '/img/react.jpg', 3);


INSERT INTO Kunde (Benutzername, PasswordHash, IstAdmin, Email, Addresse, Telefonnummer) VALUES
('anna', 'hash1', 0, 'anna@test.com', 'Wien 1', '0664111111'),
('max', 'hash2', 0, 'max@test.com', 'Graz 2', '0664222222'),
('lisa', 'hash3', 0, 'lisa@test.com', 'Linz 3', '0664333333');



INSERT INTO Bestellung (KundeId, Lieferadresse, Gesamtsumme) VALUES
(1, 'Wien 1', 59.98),
(2, 'Graz 2', 24.99),
(3, 'Linz 3', 39.99),
(1, 'Wien 1', 19.99),
(2, 'Graz 2', 29.99);

INSERT INTO Bestelldetails (BestellId, ProduktId, Menge, Preis) VALUES
(1, 1, 2, 29.99),
(2, 3, 1, 24.99),
(3, 2, 1, 39.99);

-- -------------ABFRAGEN-----------------

select * from Bestelldetails;
select * from Bestellung;
select * from Kunde;
select * from Produkt;
select * from Produkt_Typ;
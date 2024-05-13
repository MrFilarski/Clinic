-- tables
CREATE TABLE Adres
(
    idAdres      INT           NOT NULL PRIMARY KEY,
    ulica        NVARCHAR(255) NOT NULL,
    nrDomu       INT           NOT NULL,
    nrMieszkania INT           NOT NULL
);

CREATE TABLE Badanie
(
    idBadanie      INT         NOT NULL PRIMARY KEY,
    typ            VARCHAR(20) NOT NULL,
    wynik          INT         NOT NULL,
    dataWykonania  DATETIME    NOT NULL,
    IdKartaZdrowia INT         NOT NULL
);

CREATE TABLE DaneKontaktowe
(
    idDaneKontaktowe INT           NOT NULL PRIMARY KEY,
    email            NVARCHAR(255) NOT NULL,
    nrTelefonu       NVARCHAR(20)  NOT NULL,
    idOsoba          INT           NOT NULL
);

CREATE TABLE KartaZdrowia
(
    IdKartaZdrowia         INT           NOT NULL PRIMARY KEY,
    lekarzProwadzacy       NVARCHAR(255) NOT NULL,
    PrzyjmowaneLeki        NVARCHAR(255) NOT NULL,
    PrzebyteChoroby        NVARCHAR(255) NOT NULL,
    przyjmowaneSzczepionki NVARCHAR(255) NOT NULL,
    idOsoba                INT           NOT NULL
);

CREATE TABLE KonsultacjaLekarska
(
    idKonsultacjaLekarska INT           NOT NULL PRIMARY KEY,
    dataUtworzenia        DATETIME      NOT NULL,
    status                NVARCHAR(255) NOT NULL,
    godzinaKonsultacji    TIME          NOT NULL,
    objawy                NVARCHAR(255) NOT NULL,
    idOsoba               INT           NOT NULL,
    idLekarz              INT           NOT NULL
);

CREATE TABLE Lekarz
(
    idLekarz            INT NOT NULL PRIMARY KEY,
    idPracownikMedyczny INT NOT NULL
);

CREATE TABLE Osoba
(
    idOsoba       INT          NOT NULL PRIMARY KEY,
    idPrzychodnia INT          NOT NULL,
    Imie          VARCHAR(20)  NOT NULL,
    Nazwisko      VARCHAR(20)  NOT NULL,
    Pesel         NVARCHAR(20) NOT NULL,
    wiek          INT          NOT NULL,
    wynagrodzenie INT          NOT NULL,
    idAdres       INT          NOT NULL
);

CREATE TABLE Pielegniarz
(
    idPielegniarza      INT NOT NULL PRIMARY KEY,
    idPracownikMedyczny INT NOT NULL
);

CREATE TABLE PracownikMedyczny
(
    idOsoba             INT           NOT NULL,
    idPracownikMedyczny INT           NOT NULL PRIMARY KEY,
    kwalifikacje        NVARCHAR(255) NOT NULL
);

CREATE TABLE Przychodnia
(
    idPrzychodnia     INT  NOT NULL PRIMARY KEY,
    idAdres           INT  NOT NULL,
    godzinyOtwarcia   TIME NOT NULL,
    godzinyZamknięcia TIME NOT NULL
);

CREATE TABLE Rozliczenia
(
    IdRozliczenia    INT           NOT NULL PRIMARY KEY,
    kwota            MONEY         NOT NULL,
    dataRealizacji   DATETIME      NOT NULL,
    nrKontaBankowego NVARCHAR(255) NOT NULL
);

CREATE TABLE Wizyta
(
    idWizyta      INT      NOT NULL PRIMARY KEY,
    idLekarz      INT      NOT NULL,
    dataSpotkania DATETIME NOT NULL,
    idOsoba       INT      NOT NULL,
    nrSali        INT      NOT NULL
);

-- foreign keys
ALTER TABLE Badanie
    ADD CONSTRAINT FK_Badanie_KartaZdrowia
        FOREIGN KEY (IdKartaZdrowia)
            REFERENCES KartaZdrowia (IdKartaZdrowia);

ALTER TABLE DaneKontaktowe
    ADD CONSTRAINT FK_DaneKontaktowe_Osoba
        FOREIGN KEY (idOsoba)
            REFERENCES Osoba (idOsoba);

ALTER TABLE KartaZdrowia
    ADD CONSTRAINT FK_KartaZdrowia_Osoba
        FOREIGN KEY (idOsoba)
            REFERENCES Osoba (idOsoba);

ALTER TABLE KonsultacjaLekarska
    ADD CONSTRAINT FK_KonsultacjaLekarska_Lekarz
        FOREIGN KEY (idLekarz)
            REFERENCES Lekarz (idLekarz);

ALTER TABLE KonsultacjaLekarska
    ADD CONSTRAINT FK_KonsultacjaLekarska_Osoba
        FOREIGN KEY (idOsoba)
            REFERENCES Osoba (idOsoba);

ALTER TABLE Lekarz
    ADD CONSTRAINT FK_Lekarz_PracownikMedyczny
        FOREIGN KEY (idPracownikMedyczny)
            REFERENCES PracownikMedyczny (idPracownikMedyczny);

ALTER TABLE Osoba
    ADD CONSTRAINT FK_Osoba_Adres
        FOREIGN KEY (idAdres)
            REFERENCES Adres (idAdres);

ALTER TABLE Osoba
    ADD CONSTRAINT FK_Osoba_Przychodnia
        FOREIGN KEY (idPrzychodnia)
            REFERENCES Przychodnia (idPrzychodnia);

ALTER TABLE Pielegniarz
    ADD CONSTRAINT FK_Pielegniarz_PracownikMedyczny
        FOREIGN KEY (idPracownikMedyczny)
            REFERENCES PracownikMedyczny (idPracownikMedyczny);

ALTER TABLE PracownikMedyczny
    ADD CONSTRAINT FK_PracownikMedyczny_Osoba
        FOREIGN KEY (idOsoba)
            REFERENCES Osoba (idOsoba);

ALTER TABLE Przychodnia
    ADD CONSTRAINT FK_Przychodnia_Adres
        FOREIGN KEY (idAdres)
            REFERENCES Adres (idAdres);

ALTER TABLE Wizyta
    ADD CONSTRAINT FK_Wizyta_Lekarz
        FOREIGN KEY (idLekarz)
            REFERENCES Lekarz (idLekarz);

ALTER TABLE Wizyta
    ADD CONSTRAINT FK_Wizyta_Osoba
        FOREIGN KEY (idOsoba)
            REFERENCES Osoba (idOsoba);

-- End of file.
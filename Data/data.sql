-- Przykładowe dane dla tabeli Adres
INSERT INTO Adres (idAdres, ulica, nrDomu, nrMieszkania)
VALUES (1, 'ul. Wiejska', 10, 5),
       (2, 'ul. Kwiatowa', 20, 8),
       (3, 'ul. Szkolna', 15, 3),
       (4, 'ul. Leśna', 5, 2),
       (5, 'ul. Ogrodowa', 30, 12);

-- Przykładowe dane dla tabeli Badanie
INSERT INTO Badanie (idBadanie, typ, wynik, dataWykonania, IdKartaZdrowia)
VALUES (1, 'Badanie krwi', 120, '2024-01-15', 1),
       (2, 'USG', 0, '2024-01-20', 2),
       (3, 'RTG', 1, '2024-01-25', 3),
       (4, 'Badanie moczu', 80, '2024-01-10', 4),
       (5, 'EKG', 90, '2024-01-05', 5);

-- Przykładowe dane dla tabeli DaneKontaktowe
INSERT INTO DaneKontaktowe (idDaneKontaktowe, email, nrTelefonu, idOsoba)
VALUES (1, 'jan.kowalski@example.com', '123-456-789', 1),
       (2, 'anna.nowak@example.com', '987-654-321', 2),
       (3, 'marek.wisniewski@example.com', '111-222-333', 3),
       (4, 'ewa.kaminska@example.com', '444-555-666', 4),
       (5, 'adam.zielinski@example.com', '777-888-999', 5);

-- Przykładowe dane dla tabeli KartaZdrowia
INSERT INTO KartaZdrowia (IdKartaZdrowia, lekarzProwadzacy, PrzyjmowaneLeki, PrzebyteChoroby, przyjmowaneSzczepionki,
                          idOsoba)
VALUES (1, 'Dr. Nowak', 'Apap', 'Grypa', 'Szczepionka grypowania', 1),
       (2, 'Dr. Kowalczyk', 'Ibuprom', 'Angina', 'Szczepionka przeciwko grypie', 2),
       (3, 'Dr. Wisniewska', 'Paracetamol', 'Odra', 'Szczepionka przeciwko odrze', 3),
       (4, 'Dr. Zielinski', 'Aspiryna', 'Zapalenie oskrzeli', 'Brak', 4),
       (5, 'Dr. Kaminska', 'Brak', 'Brak', 'Szczepionka przeciwko COVID-19', 5);

-- Przykładowe dane dla tabeli KonsultacjaLekarska
INSERT INTO KonsultacjaLekarska (idKonsultacjaLekarska, dataUtworzenia, status, godzinaKonsultacji, objawy, idOsoba,
                                 idLekarz)
VALUES (1, '2024-01-15', 'Zaplanowana', '10:00:00', 'Ból głowy', 1, 1),
       (2, '2024-01-20', 'Zaplanowana', '11:30:00', 'Ból brzucha', 2, 2),
       (3, '2024-01-25', 'Zaplanowana', '14:00:00', 'Ból pleców', 3, 3),
       (4, '2024-01-10', 'Zaplanowana', '16:30:00', 'Gorączka', 4, 4),
       (5, '2024-01-05', 'Zaplanowana', '09:15:00', 'Katar', 5, 5);

-- Przykładowe dane dla tabeli Lekarz
INSERT INTO Lekarz (idLekarz, idPracownikMedyczny)
VALUES (1, 1),
       (2, 2),
       (3, 3),
       (4, 4),
       (5, 5);


INSERT INTO Osoba (idOsoba, idPrzychodnia, Imie, Nazwisko, Pesel, wiek, wynagrodzenie, idAdres)
VALUES (1, 1, 'Jan', 'Kowalski', '12345678901', 35, 5000, 1),
       (2, 2, 'Anna', 'Nowak', '23456789012', 40, 5500, 2),
       (3, 3, 'Marek', 'Wisniewski', '34567890123', 45, 6000, 3),
       (4, 4, 'Ewa', 'Kaminska', '45678901234', 38, 5200, 4),
       (5, 5, 'Adam', 'Zielinski', '56789012345', 42, 5300, 5);

-- Przykładowe dane dla tabeli Pielegniarz
INSERT INTO Pielegniarz (idPielegniarza, idPracownikMedyczny)
VALUES (1, 1),
       (2, 2),
       (3, 3),
       (4, 4),
       (5, 5);

-- Przykładowe dane dla tabeli PracownikMedyczny
INSERT INTO PracownikMedyczny (idOsoba, idPracownikMedyczny, kwalifikacje)
VALUES (1, 1, 'Pielęgniarka'),
       (2, 2, 'Lekarz'),
       (3, 3, 'Pielęgniarka'),
       (4, 4, 'Lekarz'),
       (5, 5, 'Pielęgniarka');

-- Przykładowe dane dla tabeli Przychodnia
INSERT INTO Przychodnia (idPrzychodnia, idAdres, godzinyOtwarcia, godzinyZamknięcia)
VALUES (1, 1, '08:00:00', '16:00:00'),
       (2, 2, '09:00:00', '17:00:00'),
       (3, 3, '10:00:00', '18:00:00'),
       (4, 4, '08:30:00', '16:30:00'),
       (5, 5, '07:00:00', '15:00:00');

-- Przykładowe dane dla tabeli Rozliczenia
INSERT INTO Rozliczenia (IdRozliczenia, kwota, dataRealizacji, nrKontaBankowego)
VALUES (1, 150.00, '2024-01-15', 'PL12345678901234567890123456'),
       (2, 200.00, '2024-01-20', 'PL23456789012345678901234567'),
       (3, 175.50, '2024-01-25', 'PL34567890123456789012345678'),
       (4, 180.25, '2024-01-10', 'PL45678901234567890123456789'),
       (5, 220.75, '2024-01-05', 'PL56789012345678901234567890');

-- Przykładowe dane dla tabeli Wizyta
INSERT INTO Wizyta (idWizyta, idLekarz, dataSpotkania, idOsoba, nrSali)
VALUES (1, 1, '2024-01-15 10:00:00', 1, 1),
       (2, 2, '2024-01-20 11:30:00', 2, 2),
       (3, 3, '2024-01-25 14:00:00', 3, 3),
       (4, 4, '2024-01-10 16:30:00', 4, 4),
       (5, 5, '2024-01-05 09:15:00', 5, 5);
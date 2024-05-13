-- Sample data for the Address table
INSERT INTO Address (AddressId, Street, HouseNumber, ApartmentNumber)
VALUES (1, 'Wiejska St.', 10, 5),
       (2, 'Flower St.', 20, 8),
       (3, 'School St.', 15, 3),
       (4, 'Forest St.', 5, 2),
       (5, 'Garden St.', 30, 12);

-- Sample data for the Examination table
INSERT INTO Examination (ExaminationId, Type, Result, ExecutionDate, HealthRecordId)
VALUES (1, 'Blood test', 120, '2024-01-15', 1),
       (2, 'Ultrasound', 0, '2024-01-20', 2),
       (3, 'X-Ray', 1, '2024-01-25', 3),
       (4, 'Urine test', 80, '2024-01-10', 4),
       (5, 'EKG', 90, '2024-01-05', 5);

-- Sample data for the ContactInformation table
INSERT INTO ContactInformation (ContactId, Email, PhoneNumber, PersonId)
VALUES (1, 'jan.kowalski@example.com', '123-456-789', 1),
       (2, 'anna.nowak@example.com', '987-654-321', 2),
       (3, 'marek.wisniewski@example.com', '111-222-333', 3),
       (4, 'ewa.kaminska@example.com', '444-555-666', 4),
       (5, 'adam.zielinski@example.com', '777-888-999', 5);

-- Sample data for the HealthRecord table
INSERT INTO HealthRecord (HealthRecordId, AttendingPhysician, MedicationsTaken, PastIllnesses, VaccinationsReceived,
                          PersonId)
VALUES (1, 'Dr. Nowak', 'Apap', 'Flu', 'Flu vaccine', 1),
       (2, 'Dr. Kowalczyk', 'Ibuprofen', 'Tonsillitis', 'Flu vaccine', 2),
       (3, 'Dr. Wisniewska', 'Paracetamol', 'Measles', 'Measles vaccine', 3),
       (4, 'Dr. Zielinski', 'Aspirin', 'Bronchitis', 'None', 4),
       (5, 'Dr. Kaminska', 'None', 'None', 'COVID-19 vaccine', 5);

-- Sample data for the MedicalConsultation table
INSERT INTO MedicalConsultation (ConsultationId, CreationDate, Status, ConsultationTime, Symptoms, PersonId, DoctorId)
VALUES (1, '2024-01-15', 'Scheduled', '10:00:00', 'Headache', 1, 1),
       (2, '2024-01-20', 'Scheduled', '11:30:00', 'Stomachache', 2, 2),
       (3, '2024-01-25', 'Scheduled', '14:00:00', 'Back pain', 3, 3),
       (4, '2024-01-10', 'Scheduled', '16:30:00', 'Fever', 4, 4),
       (5, '2024-01-05', 'Scheduled', '09:15:00', 'Runny nose', 5, 5);

-- Sample data for the Doctor table
INSERT INTO Doctor (DoctorId, MedicalStaffId)
VALUES (1, 1),
       (2, 2),
       (3, 3),
       (4, 4),
       (5, 5);

-- Sample data for the Person table
INSERT INTO Person (PersonId, ClinicId, FirstName, LastName, Pesel, Age, Salary, AddressId)
VALUES (1, 1, 'John', 'Smith', '12345678901', 35, 5000, 1),
       (2, 2, 'Anna', 'Nowak', '23456789012', 40, 5500, 2),
       (3, 3, 'Mark', 'Wisniewski', '34567890123', 45, 6000, 3),
       (4, 4, 'Eva', 'Kaminska', '45678901234', 38, 5200, 4),
       (5, 5, 'Adam', 'Zielinski', '56789012345', 42, 5300, 5);

-- Sample data for the Nurse table
INSERT INTO Nurse (NurseId, MedicalStaffId)
VALUES (1, 1),
       (2, 2),
       (3, 3),
       (4, 4),
       (5, 5);

-- Sample data for the MedicalStaff table
INSERT INTO MedicalStaff (PersonId, MedicalStaffId, Qualifications)
VALUES (1, 1, 'Nurse'),
       (2, 2, 'Doctor'),
       (3, 3, 'Nurse'),
       (4, 4, 'Doctor'),
       (5, 5, 'Nurse');

-- Sample data for the Clinic table
INSERT INTO Clinic (ClinicId, AddressId, OpeningHours, ClosingHours)
VALUES (1, 1, '08:00:00', '16:00:00'),
       (2, 2, '09:00:00', '17:00:00'),
       (3, 3, '10:00:00', '18:00:00'),
       (4, 4, '08:30:00', '16:30:00'),
       (5, 5, '07:00:00', '15:00:00');

-- Sample data for the Settlements table
INSERT INTO Settlements (SettlementId, Amount, RealizationDate, BankAccountNumber)
VALUES (1, 150.00, '2024-01-15', 'PL12345678901234567890123456'),
       (2, 200.00, '2024-01-20', 'PL23456789012345678901234567'),
       (3, 175.50, '2024-01-25', 'PL34567890123456789012345678'),
       (4, 180.25, '2024-01-10', 'PL45678901234567890123456789'),
       (5, 220.75, '2024-01-05', 'PL56789012345678901234567890');

-- Sample data for the Visit table
INSERT INTO Visit (VisitId, DoctorId, MeetingDate, PersonId, RoomNumber)
VALUES (1, 1, '2024-01-15 10:00:00', 1, 1),
       (2, 2, '2024-01-20 11:30:00', 2, 2),
       (3, 3, '2024-01-25 14:00:00', 3, 3),
       (4, 4, '2024-01-10 16:30:00', 4, 4),
       (5, 5, '2024-01-05 09:15:00', 5, 5),
       (6, 2, '2024-01-05 09:15:00', 5, 5);

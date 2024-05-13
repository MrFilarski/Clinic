-- tables 

CREATE TABLE Address
(
    AddressId       INT           NOT NULL PRIMARY KEY,
    Street          NVARCHAR(255) NOT NULL,
    HouseNumber     INT           NOT NULL,
    ApartmentNumber INT           NOT NULL
);

CREATE TABLE Examination
(
    ExaminationId  INT         NOT NULL PRIMARY KEY,
    Type           VARCHAR(20) NOT NULL,
    Result         INT         NOT NULL,
    ExecutionDate  DATETIME    NOT NULL,
    HealthRecordId INT         NOT NULL
);

CREATE TABLE ContactInformation
(
    ContactId   INT           NOT NULL PRIMARY KEY,
    Email       NVARCHAR(255) NOT NULL,
    PhoneNumber NVARCHAR(20)  NOT NULL,
    PersonId    INT           NOT NULL
);

CREATE TABLE HealthRecord
(
    HealthRecordId       INT           NOT NULL PRIMARY KEY,
    AttendingPhysician   NVARCHAR(255) NOT NULL,
    MedicationsTaken     NVARCHAR(255) NOT NULL,
    PastIllnesses        NVARCHAR(255) NOT NULL,
    VaccinationsReceived NVARCHAR(255) NOT NULL,
    PersonId             INT           NOT NULL
);

CREATE TABLE MedicalConsultation
(
    ConsultationId   INT           NOT NULL PRIMARY KEY,
    CreationDate     DATETIME      NOT NULL,
    Status           NVARCHAR(255) NOT NULL,
    ConsultationTime TIME          NOT NULL,
    Symptoms         NVARCHAR(255) NOT NULL,
    PersonId         INT           NOT NULL,
    DoctorId         INT           NOT NULL
);

CREATE TABLE Doctor
(
    DoctorId       INT NOT NULL PRIMARY KEY,
    MedicalStaffId INT NOT NULL
);

CREATE TABLE Person
(
    PersonId  INT          NOT NULL PRIMARY KEY,
    ClinicId  INT          NOT NULL,
    FirstName VARCHAR(20)  NOT NULL,
    LastName  VARCHAR(20)  NOT NULL,
    Pesel     NVARCHAR(20) NOT NULL,
    Age       INT          NOT NULL,
    Salary    INT          NOT NULL,
    AddressId INT          NOT NULL
);

CREATE TABLE Nurse
(
    NurseId        INT NOT NULL PRIMARY KEY,
    MedicalStaffId INT NOT NULL
);

CREATE TABLE MedicalStaff
(
    PersonId       INT           NOT NULL,
    MedicalStaffId INT           NOT NULL PRIMARY KEY,
    Qualifications NVARCHAR(255) NOT NULL
);

CREATE TABLE Clinic
(
    ClinicId     INT  NOT NULL PRIMARY KEY,
    AddressId    INT  NOT NULL,
    OpeningHours TIME NOT NULL,
    ClosingHours TIME NOT NULL
);

CREATE TABLE Settlements
(
    SettlementId      INT           NOT NULL PRIMARY KEY,
    Amount            MONEY         NOT NULL,
    RealizationDate   DATETIME      NOT NULL,
    BankAccountNumber NVARCHAR(255) NOT NULL
);

CREATE TABLE Visit
(
    VisitId     INT      NOT NULL PRIMARY KEY,
    DoctorId    INT      NOT NULL,
    MeetingDate DATETIME NOT NULL,
    PersonId    INT      NOT NULL,
    RoomNumber  INT      NOT NULL
);

-- foreign keys
ALTER TABLE Examination
    ADD CONSTRAINT FK_Examination_HealthRecord
        FOREIGN KEY (HealthRecordId)
            REFERENCES HealthRecord (HealthRecordId);

ALTER TABLE ContactInformation
    ADD CONSTRAINT FK_ContactInformation_Person
        FOREIGN KEY (PersonId)
            REFERENCES Person (PersonId);

ALTER TABLE HealthRecord
    ADD CONSTRAINT FK_HealthRecord_Person
        FOREIGN KEY (PersonId)
            REFERENCES Person (PersonId);

ALTER TABLE MedicalConsultation
    ADD CONSTRAINT FK_MedicalConsultation_Doctor
        FOREIGN KEY (DoctorId)
            REFERENCES Doctor (DoctorId);

ALTER TABLE MedicalConsultation
    ADD CONSTRAINT FK_MedicalConsultation_Person
        FOREIGN KEY (PersonId)
            REFERENCES Person (PersonId);

ALTER TABLE Doctor
    ADD CONSTRAINT FK_Doctor_MedicalStaff
        FOREIGN KEY (MedicalStaffId)
            REFERENCES MedicalStaff (MedicalStaffId);

ALTER TABLE Person
    ADD CONSTRAINT FK_Person_Address
        FOREIGN KEY (AddressId)
            REFERENCES Address (AddressId);

ALTER TABLE Person
    ADD CONSTRAINT FK_Person_Clinic
        FOREIGN KEY (ClinicId)
            REFERENCES Clinic (ClinicId);

ALTER TABLE Nurse
    ADD CONSTRAINT FK_Nurse_MedicalStaff
        FOREIGN KEY (MedicalStaffId)
            REFERENCES MedicalStaff (MedicalStaffId);

ALTER TABLE MedicalStaff
    ADD CONSTRAINT FK_MedicalStaff_Person
        FOREIGN KEY (PersonId)
            REFERENCES Person (PersonId);

ALTER TABLE Clinic
    ADD CONSTRAINT FK_Clinic_Address
        FOREIGN KEY (AddressId)
            REFERENCES Address (AddressId);

ALTER TABLE Visit
    ADD CONSTRAINT FK_Visit_Doctor
        FOREIGN KEY (DoctorId)
            REFERENCES Doctor (DoctorId);

ALTER TABLE Visit
    ADD CONSTRAINT FK_Visit_Person
        FOREIGN KEY (PersonId)
            REFERENCES Person (PersonId);

-- End of file.

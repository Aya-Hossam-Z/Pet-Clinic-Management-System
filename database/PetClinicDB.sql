CREATE DATABASE PetClinicDB;
GO

USE PetClinicDB;
GO

CREATE TABLE Owner (
    OwnerID  CHAR(9)      NOT NULL,
    FullName VARCHAR(100) NOT NULL,
    Phone    CHAR(11),
    Email    VARCHAR(100),
    Address  VARCHAR(200),
    PRIMARY KEY (OwnerID)
);

CREATE TABLE Doctor (
    DoctorID       CHAR(9)      NOT NULL,
    FullName       VARCHAR(100) NOT NULL,
    Email          VARCHAR(100),
    Phone          CHAR(11),
    Specialization VARCHAR(50),
    PRIMARY KEY (DoctorID)
);

CREATE TABLE Pet (
    PetID          CHAR(9)     NOT NULL,
    PetName        VARCHAR(50) NOT NULL,
    AnimalType     VARCHAR(30),
    AnimalCategory VARCHAR(30),
    BreedID        CHAR(9),
    AnimalAge      INT,
    OwnerID        CHAR(9)     NOT NULL,
    PRIMARY KEY (PetID),
    FOREIGN KEY (OwnerID) REFERENCES Owner(OwnerID)
        ON DELETE NO ACTION ON UPDATE CASCADE
);

CREATE TABLE Appointment (
    AppointmentID   CHAR(9)     NOT NULL,
    AppointmentDate DATE        NOT NULL,
    AppointmentTime VARCHAR(10),
    Status          VARCHAR(20),
    PetID           CHAR(9)     NOT NULL,
    DoctorID        CHAR(9)     NOT NULL,
    PRIMARY KEY (AppointmentID),
    FOREIGN KEY (PetID) REFERENCES Pet(PetID)
        ON DELETE NO ACTION ON UPDATE CASCADE,
    FOREIGN KEY (DoctorID) REFERENCES Doctor(DoctorID)
        ON DELETE NO ACTION ON UPDATE CASCADE
);

CREATE TABLE MedicalRecord (
    RecordID      CHAR(9)      NOT NULL,
    Diagnosis     VARCHAR(200),
    RecordDate    DATE,
    AppointmentID CHAR(9)      NOT NULL,
    PRIMARY KEY (RecordID),
    UNIQUE (AppointmentID),
    FOREIGN KEY (AppointmentID) REFERENCES Appointment(AppointmentID)
        ON DELETE NO ACTION ON UPDATE CASCADE
);

CREATE TABLE Treatment (
    TreatmentID  CHAR(9)      NOT NULL,
    MedicineName VARCHAR(100),
    Dosage       VARCHAR(50),
    Duration     VARCHAR(50),
    RecordID     CHAR(9)      NOT NULL,
    PRIMARY KEY (TreatmentID),
    FOREIGN KEY (RecordID) REFERENCES MedicalRecord(RecordID)
        ON DELETE NO ACTION ON UPDATE CASCADE
);
GO

INSERT INTO Owner (OwnerID, FullName, Phone, Email, Address) VALUES
('100000001', 'Ahmed Hassan', '01011111111', 'ahmed@mail.com', 'Menouf'),
('100000002', 'Sara Mahmoud', '01022222222', 'sara@mail.com', 'Shebin El-Kom'),
('100000003', 'Omar Ali', '01033333333', 'omar@mail.com', 'Tanta');

INSERT INTO Doctor (DoctorID, FullName, Email, Phone, Specialization) VALUES
('200000001', 'Dr. Ahmed Samir', 'samir@clinic.com', '01044444444', 'General'),
('200000002', 'Dr. Mona Hassan', 'mona@clinic.com', '01055555555', 'Surgery');

INSERT INTO Pet (PetID, PetName, AnimalType, AnimalCategory, BreedID, AnimalAge, OwnerID) VALUES
('300000001', 'Max', 'Dog', 'Mammal', '700000001', 3, '100000001'),
('300000002', 'Luna', 'Cat', 'Mammal', '700000002', 2, '100000001'),
('300000003', 'Coco', 'Bird', 'Avian', '700000003', 1, '100000002'),
('300000004', 'Rocky', 'Dog', 'Mammal', '700000001', 5, '100000003');

INSERT INTO Appointment (AppointmentID, AppointmentDate, AppointmentTime, Status, PetID, DoctorID) VALUES
('400000001', '2026-12-01', '10:00', 'Completed', '300000001', '200000001'),
('400000002', '2026-12-02', '11:30', 'Completed', '300000002', '200000002'),
('400000003', '2026-12-03', '09:00', 'Cancelled', '300000003', '200000001'),
('400000004', '2026-12-15', '12:00', 'Scheduled', '300000004', '200000001');

INSERT INTO MedicalRecord (RecordID, Diagnosis, RecordDate, AppointmentID) VALUES
('500000001', 'Skin infection', '2026-12-01', '400000001'),
('500000002', 'Broken paw', '2026-12-02', '400000002');

INSERT INTO Treatment (TreatmentID, MedicineName, Dosage, Duration, RecordID) VALUES
('600000001', 'Antibiotic Cream', 'Twice daily', '7 days', '500000001'),
('600000002', 'Vitamin Syrup', '5 ml daily', '14 days', '500000001'),
('600000003', 'Painkiller', 'Once daily', '5 days', '500000002');
GO

SELECT Pet.PetName, Pet.AnimalType, Owner.FullName
FROM Pet
JOIN Owner ON Pet.OwnerID = Owner.OwnerID;

SELECT Appointment.AppointmentDate, Pet.PetName, Doctor.FullName, Appointment.Status
FROM Appointment
JOIN Pet ON Appointment.PetID = Pet.PetID
JOIN Doctor ON Appointment.DoctorID = Doctor.DoctorID;

SELECT Pet.PetName, MedicalRecord.Diagnosis, Treatment.MedicineName
FROM Treatment
JOIN MedicalRecord ON Treatment.RecordID = MedicalRecord.RecordID
JOIN Appointment ON MedicalRecord.AppointmentID = Appointment.AppointmentID
JOIN Pet ON Appointment.PetID = Pet.PetID;

SELECT Doctor.FullName, COUNT(Appointment.AppointmentID) AS Total
FROM Doctor
JOIN Appointment ON Doctor.DoctorID = Appointment.DoctorID
GROUP BY Doctor.FullName;

SELECT Owner.FullName, COUNT(Pet.PetID) AS PetsCount
FROM Owner
JOIN Pet ON Owner.OwnerID = Pet.OwnerID
GROUP BY Owner.FullName
HAVING COUNT(Pet.PetID) > 1;
GO
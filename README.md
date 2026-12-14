# Pet Medical Record & Appointment System (PetClinicDB)

A database-driven RESTful API for managing a veterinary clinic, built as a Database Systems course project. The system handles pet owners, pets, doctors, appointments, medical records, and treatments using a **Database-First** approach with **SQL Server** and **ASP.NET Core Web API**.

## Tech Stack
- **Database:** Microsoft SQL Server (T-SQL)
- **Backend:** ASP.NET Core Web API (.NET 9), Entity Framework Core (Database-First)
- **Architecture:** Generic Repository Pattern with Dependency Injection
- **API Documentation:** Swagger / OpenAPI

## Database Schema Overview
- **Owner:** Stores pet owner details (`OwnerID` PK).
- **Pet:** Stores pet information linked to an owner (`PetID` PK, `OwnerID` FK).
- **Doctor:** Stores veterinarian details and specialization (`DoctorID` PK).
- **Appointment:** Manages scheduled visits between pets and doctors (`AppointmentID` PK, `PetID` FK, `DoctorID` FK).
- **MedicalRecord:** Stores diagnosis per appointment in a 1:1 relationship (`RecordID` PK, `AppointmentID` Unique FK).
- **Treatment:** Stores prescribed medications linked to a medical record (`TreatmentID` PK, `RecordID` FK).

## API Endpoints
All entities support full CRUD operations (`GET`, `GET/{id}`, `POST`, `PUT/{id}`, `DELETE/{id}`):
- `/api/Owners`
- `/api/Pets`
- `/api/Doctors`
- `/api/Appointments`
- `/api/MedicalRecords`
- `/api/Treatments`

## How to Run Locally

1. **Set up the Database:**
   - Open SQL Server Management Studio (SSMS).
   - Run the script located at `database/PetClinicDB.sql` to create `PetClinicDB`, its tables, and sample data.

2. **Configure the Connection String:**
   - Open `DB-Project/appsettings.json`.
   - Update `DefaultConnection` with your local SQL Server instance name if different from `.`.

3. **Run the API:**
   - Open `DB-Project` in Visual Studio and press `F5`, or run via terminal:
     ```bash
     cd DB-Project
     dotnet run
     ```
   - Open Swagger UI in your browser at `https://localhost:7096/swagger`.

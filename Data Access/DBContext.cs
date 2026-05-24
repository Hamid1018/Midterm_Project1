using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.Sqlite;

namespace Midterm_Project1.Data_Access
{
    public class DBContext
    {
       public static string ConnectionString = "Data Source = hospital.db";
        public void CreateTable() {

            using (SqliteConnection conn = new SqliteConnection(DBContext.ConnectionString))
            {
                conn.Open();

                string[] queries = {
                @"CREATE TABLE IF NOT EXISTS Patients (
                    patientId  TEXT PRIMARY KEY,
                    name       TEXT    NOT NULL,
                    age        INTEGER NOT NULL,
                    disease    TEXT    NOT NULL
                );",

                @"CREATE TABLE IF NOT EXISTS Doctors (
                    doctorId       TEXT    PRIMARY KEY,
                    name           TEXT    NOT NULL,
                    specialization TEXT    NOT NULL
                );",
                

                @"CREATE TABLE IF NOT EXISTS Appointments (
                    appointmentId TEXT PRIMARY KEY ,
                    patientId     TEXT NOT NULL,
                    doctorId      TEXT NOT NULL,
                    PatientName   TEXT    NOT NULL,
                    date          TEXT    NOT NULL,
                    FOREIGN KEY (patientId) REFERENCES Patients(patientId),
                    FOREIGN KEY (doctorId)  REFERENCES Doctors(doctorId),
                    FOREIGN KEY (PatientName) REFERENCES Patients(name)
                );",

                @"CREATE TABLE IF NOT EXISTS MedicalRecords (
                    recordId     TEXT PRIMARY KEY ,
                    patientId    TEXT NOT NULL,
                    prescription TEXT    NOT NULL,
                    notes        TEXT,
                    FOREIGN KEY (PatientId) REFERENCES Patients(PatientId)
                );"
            };
                foreach(var query in queries)
                {
                    SqliteCommand cmd = new SqliteCommand(query, conn);
                    cmd.ExecuteNonQuery();
                }

            }
        
        }



    }
}

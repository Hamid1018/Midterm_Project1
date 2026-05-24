using Microsoft.Data.Sqlite;
using Midterm_Project1.Interfaces;
using Midterm_Project1.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Midterm_Project1.Data_Access
{
    public class MedicalRecordRepository : IMedicalRecordRepository
    {
        private readonly DBContext context;

        public MedicalRecordRepository(DBContext con)
        {
            context = con;
        }


        public void Add(MedicalRecord MR)
        {
            using (var connection = new SqliteConnection(DBContext.ConnectionString))
            {
                connection.Open();


                string query = @"INSERT INTO MedicalRecords (recordId, patientId, prescription, notes) VALUES (@recordid, @patientid, @prescription, @notes);";

                SqliteCommand command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@@recordid", MR.RecordId);
                command.Parameters.AddWithValue("@patientid", MR.PatientId);
                command.Parameters.AddWithValue("@prescription", MR.Prescription);
                command.Parameters.AddWithValue("@notes", MR.Notes);
                command.ExecuteNonQuery();
            }

        }

        public List<MedicalRecord> GetAll()
        {
            using (SqliteConnection conn = new SqliteConnection())
            {
                conn.Open();
                string query = @"Select * from MedicalRecords";
                SqliteCommand command = new SqliteCommand(query, conn);

                var reader = command.ExecuteReader();

                List<MedicalRecord> medicalrecords = new List<MedicalRecord>();
                while (reader.Read())
                {
                    medicalrecords.Add(new MedicalRecord
                    (
                        reader["recordId"].ToString(),
                        reader["patientId"].ToString(),
                        reader["Prescription"].ToString(),
                        reader["Notes"].ToString()

                    ));

                }
                return medicalrecords;

            }
        }

        public MedicalRecord GetbypatientId(string id)
        {
            using (SqliteConnection conn = new SqliteConnection(DBContext.ConnectionString))
            {
                conn.Open();
                string query = @"SELECT personId, patientId, Prescription, Notes  FROM MedicalRecords WHERE patientId = @id; ";
                SqliteCommand cmd = new SqliteCommand(query, conn);
                cmd.Parameters.AddWithValue("@patientid", id);
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new MedicalRecord(
                        reader["recordId"].ToString(),
                        reader["patientId"].ToString(),
                        reader["Prescription"].ToString(),
                        reader["Notes"].ToString()
                        );

                }
                else
                {

                    return null;
                }

            }
        }
    }
}

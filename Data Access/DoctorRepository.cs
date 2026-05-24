using Microsoft.Data.Sqlite;
using Midterm_Project1.Interfaces;
using Midterm_Project1.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Midterm_Project1.Data_Access
{
    public class DoctorRepository : IDoctorRepository
    {

        private readonly DBContext context;

        public DoctorRepository(DBContext con)
        {
            this.context = context;
        }

        public void Add(Doctor D)
        {
            using (var connection = new SqliteConnection(DBContext.ConnectionString))
            {
                connection.Open();


                string query = @"INSERT INTO Doctors (DoctorId, Name, Specialization) VALUES (@doctorid, name, specialization);";
                SqliteCommand command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@DoctorId", D.PersonId);
                command.Parameters.AddWithValue("@Name", D.Name);
                command.Parameters.AddWithValue("@Specialization", D.Specialization);
                
                command.ExecuteNonQuery();
            }

        }

        public void Delete(string id)
        {
            using (SqliteConnection conn = new SqliteConnection())
            {
                conn.Open();
                string query = @"DELETE FROM Patients WHERE personid = @id;";
                SqliteCommand command = new SqliteCommand(query, conn);

                command.Parameters.AddWithValue("@personid", id);
                command.ExecuteNonQuery();
            }

        }

        public List<Doctor> GetAll()
        {
            using (SqliteConnection conn = new SqliteConnection())
            {
                conn.Open();
                string query = @"Select * from MedicalRecords";
                SqliteCommand command = new SqliteCommand(query, conn);

                var reader = command.ExecuteReader();

                List<Doctor> doctors = new List<Doctor>();
                while (reader.Read())
                {
                    doctors.Add(new Doctor
                    (
                        reader["personId"].ToString(),
                        reader["Name"].ToString(),
                        reader["specialization"].ToString()

                    ));

                }
                return doctors;

            }

        }

        public Doctor GetDoc(string id)
        {
            using (SqliteConnection conn = new SqliteConnection(DBContext.ConnectionString))
            {
                conn.Open();
                string query = @"SELECT DoctorId, Name, Specialization, Notes  FROM Doctors WHERE DoctorId = @id; ";
                SqliteCommand cmd = new SqliteCommand(query, conn);
                cmd.Parameters.AddWithValue("@patientid", id);
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Doctor(
                       reader["personId"].ToString(),
                        reader["Name"].ToString(),
                        reader["specialization"].ToString()

                        );

                }
                else
                {

                    return null;
                }

            }

        }

        public void Update(Doctor D)
        {
            using (SqliteConnection conn = new SqliteConnection(DBContext.ConnectionString))
            {
                conn.Open();
                string query = @"update Doctors set Name = @name , Specialization = @specialization where DoctorId = @id;";
                SqliteCommand command = new SqliteCommand(query, conn);
                command.Parameters.AddWithValue("@DoctorId", D.PersonId);
                command.Parameters.AddWithValue("@Name", D.Name);
                command.Parameters.AddWithValue("@Specialization", D.Specialization);


                command.ExecuteNonQuery();
            }
        }
    }
}

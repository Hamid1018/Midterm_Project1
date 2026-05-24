using System;
using System.Collections.Generic;
using System.Text;
using Midterm_Project1.Interfaces;
using Midterm_Project1.Models;
using Microsoft.Data.Sqlite;
using System.Security.Cryptography;


namespace Midterm_Project1.Data_Access
{
    public class PatientRepository : IPatientRepository
    {

        private readonly DBContext context;

        public PatientRepository(DBContext cont)
        {
            this.context = cont;
        }


        public void Add(Patient P)
        {

            using (var connection = new SqliteConnection(DBContext.ConnectionString))
            {
                connection.Open();
                

                string query  = @"INSERT INTO Patients (persontid, name, Age, Disease) VALUES (@id, @name, @age, @disease);";

                SqliteCommand command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@id", P.personid);
                command.Parameters.AddWithValue("@name", P.name); 
                command.Parameters.AddWithValue("@age", P.Age);
                command.Parameters.AddWithValue("@disease", P.Disease);

                command.ExecuteNonQuery();
            }

        }

        public void Delete(string id)
        {
            using(SqliteConnection conn = new SqliteConnection())
            {
                conn.Open();
                string query = @"DELETE FROM Patients WHERE personid = @id;";
                SqliteCommand command = new SqliteCommand(query, conn);

                command.Parameters.AddWithValue("@personid", id);
                command.ExecuteNonQuery();
            }
        }

        public List<Patient> GetAllPatients()
        {
            using (SqliteConnection conn = new SqliteConnection())
            {
                conn.Open();
                string query = @"Select * from Patients";
                SqliteCommand command = new SqliteCommand(query, conn);

                var reader = command.ExecuteReader();

                List<Patient> Patients = new List<Patient>();
                while (reader.Read())
                {
                    Patients.Add(new Patient
                    (
                        reader["personid"].ToString(),
                        reader["name"].ToString(),
                        Convert.ToInt32(reader["age"]),
                        reader["disease"].ToString()

                    ));
                    
                }
                return Patients;



            }

        }

        public Patient GetById(string id)
        {
            using (SqliteConnection conn = new SqliteConnection(DBContext.ConnectionString))
            {
                conn.Open();
                string query = @"SELECT Id, Name, Age, Disease  FROM Patients WHERE Id = @id; ";
                SqliteCommand cmd = new SqliteCommand(query, conn);
                cmd.Parameters.AddWithValue("@personid", id);
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Patient(
                         reader["personid"].ToString(),
                        reader["name"].ToString(),
                        Convert.ToInt32(reader["age"]),
                        reader["disease"].ToString()

                        );

                }else
                {

                    return null;
                }

            }
        }

        public void Update(Patient P)
        {
            using(SqliteConnection conn = new SqliteConnection(DBContext.ConnectionString))
            {
                conn.Open();
                string query = @"update Patients set Name = @name , Age = @age, Disease = @disease where PatientId = @id;";
                SqliteCommand command = new SqliteCommand(query, conn);
                command.Parameters.AddWithValue("@id", P.personid);
                command.Parameters.AddWithValue("@name", P.name);
                command.Parameters.AddWithValue("@age", P.Age);
                command.Parameters.AddWithValue("@disease", P.Disease);


                command.ExecuteNonQuery();
            }
        }
    }
}

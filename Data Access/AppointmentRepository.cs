using Microsoft.Data.Sqlite;
using Midterm_Project1.Interfaces;
using Midterm_Project1.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Midterm_Project1.Data_Access
{
    public class AppointmentRepository : IAppointmentRepository
    {

        private readonly DBContext context;

        public AppointmentRepository(DBContext cont)
        {
            context = cont;
        }

        public void Create(Appointment A)
        {
            using (var connection = new SqliteConnection(DBContext.ConnectionString))
            {
                connection.Open();

        
        string query = @"INSERT INTO Appointments (appointmentId,patientId, doctorId, PatientName, Date) VALUES (@appointmentid,@patientid, @doctorid, @name, @date);";
                SqliteCommand command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@appointmentId", A.AppointmentId);
                command.Parameters.AddWithValue("@patientId", A.PatientId);
                command.Parameters.AddWithValue("@doctorId", A.DoctorId);
                command.Parameters.AddWithValue("@PatienName", A.Patientname);
                command.Parameters.AddWithValue("@date", A.Date);
                
                command.ExecuteNonQuery();
            }

        }

        public Appointment GetAppointemntByDoctor(string id)
        {
            using (SqliteConnection conn = new SqliteConnection(DBContext.ConnectionString))
            {
                
                conn.Open();
                string query = @"SELECT appointmentId,patientId, doctorId, PatientName, date  FROM Appointments WHERE DoctorId = @id; ";
                SqliteCommand cmd = new SqliteCommand(query, conn);
                cmd.Parameters.AddWithValue("@doctorId", id);
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Appointment(
                        reader["appointmentId"].ToString(),
                       reader["patientId"].ToString(),
                       reader["doctorId"].ToString(),
                        reader["PatientName"].ToString(),
                       Convert.ToDateTime(reader["date"])
                       


                        );

                }
                else
                {

                    return null;
                }

            }

        }

        public Appointment GetAppointemntByPatient(string id)
        {
            using (SqliteConnection conn = new SqliteConnection(DBContext.ConnectionString))
            {

                
                conn.Open();
                string query = @"SELECT a.appointmentId, a.patientId, a.doctorId, a.date,
                                p.name, p.age, p.disease
                         FROM Appointments a
                         INNER JOIN Patients p ON a.patientId = p.patientId
                         WHERE a.PatientId = @PatientId;";
                SqliteCommand cmd = new SqliteCommand(query, conn);
                cmd.Parameters.AddWithValue("@doctorid", id);
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Appointment(
                       reader["appointmentId"].ToString(),
                       reader["patientId"].ToString(),
                       reader["doctorId"].ToString(),
                       reader["PatientName"].ToString(),
                       Convert.ToDateTime(reader["date"])
                       
                        );
                    Console.WriteLine($"Patient Age     : {reader["Age"]}");
                    Console.WriteLine($"Patient Disease : {reader["Disease"]}");

                }
                else
                {

                    return null;
                }

            }

        }

        public List<Appointment> ViewAll()
        {
            using (SqliteConnection conn = new SqliteConnection())
            {
                conn.Open();
                string query = @"Select * from Appointments";
                SqliteCommand command = new SqliteCommand(query, conn);

                var reader = command.ExecuteReader();

                

                List<Appointment> appointments = new List<Appointment>();
                while (reader.Read())
                {
                    appointments.Add(new Appointment
                    (
                       reader["appointmentId"].ToString(),
                       reader["patientId"].ToString(),
                       reader["doctorId"].ToString(),
                       reader["PatientName"].ToString(),
                       Convert.ToDateTime(reader["date"])
                       


                    ));

                }
                return appointments;

            }

        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Midterm_Project1.Models
{
    public class Appointment
    {
        private string appointmentId;
        private string patientId;
        private string doctorId;
        private string PatientName;
        private DateTime date;

        // Constructor
        public Appointment(string appointmentId, string patientId, string doctorId, string patientname, DateTime date)
        {
            this.appointmentId = appointmentId;
            this.patientId = patientId;
            this.doctorId = doctorId;
            this.PatientName = patientname;
            this.date = date;
            
        }

        // Getter & Setter for AppointmentId
        public string AppointmentId
        {
            get { return appointmentId; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    appointmentId = value;
                else
                    Console.WriteLine("Appointment ID cannot be negative.");
            }
        }

        public string Patientname
        {
            get { return PatientName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    PatientName = value;
                else
                    Console.WriteLine("PatientName  cannot be empty.");
            }
        }

        // Getter & Setter for PatientId
        public string PatientId
        {
            get { return patientId; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    patientId = value;
                else
                    Console.WriteLine("Patient ID cannot be negative.");
            }
        }

        // Getter & Setter for DoctorId
        public string DoctorId
        {
            get { return doctorId; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    doctorId = value;
                else
                    Console.WriteLine("Doctor ID cannot be negative.");
            }
        }

        // Getter & Setter for Date
        public DateTime Date
        {
            get { return date; }
            set
            {
                if (date!=null)
                    date = value;
                else
                    Console.WriteLine("Date cannot be empty.");
            }
        }

        

        // Display Info
        public void DisplayInfo()
        {
            Console.WriteLine("-----------------------------");
            Console.WriteLine($"Appointment ID : {AppointmentId}");
            Console.WriteLine($"Patient ID     : {PatientId}");
            Console.WriteLine($"Doctor ID      : {DoctorId}");
            Console.WriteLine($"PatientName      :{PatientName}");
            Console.WriteLine($"Date           : {Date}");
            Console.WriteLine("-----------------------------");
        }
    }
}

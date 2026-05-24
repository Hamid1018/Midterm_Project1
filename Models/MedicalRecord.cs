using System;
using System.Collections.Generic;
using System.Text;

namespace Midterm_Project1.Models
{
    public class MedicalRecord
    {
        
        private string recordId;
        private string patientId;
        private string prescription;
        private string notes;

        // Constructor
        public MedicalRecord(string recordId, string patientId, string prescription, string notes)
        {
            this.recordId = recordId;
            this.patientId = patientId;
            this.prescription = prescription;
            this.notes = notes;
        }

        // Getter & Setter for RecordId
        public string RecordId
        {
            get { return recordId; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    recordId = value;
                else
                    Console.WriteLine("Record ID cannot be empty .");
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
                    Console.WriteLine("Patient ID cannot be empty.");
            }
        }

        // Getter & Setter for Prescription
        public string Prescription
        {
            get { return prescription; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    prescription = value;
                else
                    Console.WriteLine("Prescription cannot be empty.");
            }
        }

        // Getter & Setter for Notes
        public string Notes
        {
            get { return notes; }
            set { notes = value; }  // Notes are optional, no validation needed
        }

        // Display Info
        public void DisplayInfo()
        {
            Console.WriteLine("-----------------------------");
            Console.WriteLine($"Record ID    : {RecordId}");
            Console.WriteLine($"Patient ID   : {PatientId}");
            Console.WriteLine($"Prescription : {Prescription}");
            Console.WriteLine($"Notes        : {(string.IsNullOrWhiteSpace(Notes) ? "N/A" : Notes)}");
            Console.WriteLine("-----------------------------");
        }
    }
}

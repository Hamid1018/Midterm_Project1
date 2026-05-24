using Midterm_Project1.Data_Access;
using Midterm_Project1.Service;
using Midterm_Project1.Models;
using Midterm_Project1.Interfaces;
using System;

namespace Midterm_Project1
{
    class Program
    {

        static PatientService patientService;
        static DoctorService doctorService;
        static AppointmentService appointmentService;
        static MedicalRecordService recordService;

        static void Main(string[] args)
        {
            DBContext context = new DBContext();
            context.CreateTable();

            patientService = new PatientService(new PatientRepository(context));
            doctorService = new DoctorService(new DoctorRepository(context));
            appointmentService = new AppointmentService(new AppointmentRepository(context));
            recordService = new MedicalRecordService(new MedicalRecordRepository(context));


            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("   SMART HOSPITAL MANAGEMENT SYSTEM   ");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Patient Management");
                Console.WriteLine("2. Doctor Management");
                Console.WriteLine("3. Appointment Management");
                Console.WriteLine("4. Medical Record Management");
                Console.WriteLine("5. Exit");
                Console.WriteLine("========================================");
                Console.Write("Enter your choice (1-5): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": PatientManagementMenu(); break;
                    case "2": DoctorManagementMenu(); break;
                    case "3": AppointmentManagementMenu(); break;
                    case "4": MedicalRecordManagementMenu(); break;
                    case "5":
                        exit = true;
                        Console.WriteLine("Exiting the system. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid input. Please enter a number between 1 and 5.");
                        Console.WriteLine("Press any key to try again...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // --- PATIENT MANAGEMENT MENU ---
        static void PatientManagementMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("         PATIENT MANAGEMENT            ");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Add Patient");
                Console.WriteLine("2. View All Patients");
                Console.WriteLine("3. Search Patient by ID");
                Console.WriteLine("4. Delete Patient");
                Console.WriteLine("5. Back to Main Menu");
                Console.WriteLine("========================================");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter Patient ID     : ");
                        string patientId = Console.ReadLine();
                        Console.Write("Enter Name    : ");
                        string name = Console.ReadLine();

                        Console.Write("Enter Age     : ");
                        int age = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter Disease : ");
                        string disease = Console.ReadLine();

                        Patient p = new Patient(patientId, name, age, disease);
                        patientService.AddPatient(p);
                        Console.WriteLine("Patient added successfully!");
                        Console.ReadKey();
                        break;

                    case "2":
                        List<Patient> patients = patientService.GetAllPatients();
                        if (patients.Count == 0)
                            Console.WriteLine("No patients found.");
                        else
                            foreach (var patient in patients)
                                patient.DisplayInfo();
                        Console.ReadKey();
                        break;

                    case "3":
                        Console.Write("Enter Patient ID: ");
                        string searchId = Console.ReadLine();
                        Patient found = patientService.GetPatientById(searchId);
                        if (found != null)
                            found.DisplayInfo();
                        else
                            Console.WriteLine("Patient not found.");
                        Console.ReadKey();
                        break;

                    case "4":
                        Console.Write("Enter Patient ID to Delete: ");
                        string deleteId = Console.ReadLine();
                        patientService.DeletePatient(deleteId);
                        Console.WriteLine("Patient deleted successfully!");
                        Console.ReadKey();
                        break;

                    case "5":
                        back = true;
                        break;

                    default:
                        Console.WriteLine("Invalid option. Press any key to try again...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // --- DOCTOR MANAGEMENT MENU ---
        static void DoctorManagementMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("          DOCTOR MANAGEMENT            ");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Add Doctor");
                Console.WriteLine("2. View All Doctors");
                Console.WriteLine("3. Back to Main Menu");
                Console.WriteLine("========================================");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter ID          : ");
                        string id = Console.ReadLine();

                        Console.Write("Enter Name           : ");
                        string name = Console.ReadLine();

                        Console.Write("Enter Specialization : ");
                        string specialization = Console.ReadLine();

                        Doctor d = new Doctor(id, name, specialization);
                        doctorService.AddDoctor(d);
                        Console.WriteLine("Doctor added successfully!");
                        Console.ReadKey();
                        break;

                    case "2":
                        List<Doctor> doctors = doctorService.GetAllDoctors();
                        if (doctors.Count == 0)
                            Console.WriteLine("No doctors found.");
                        else
                            foreach (var doctor in doctors)
                                doctor.DisplayInfo();
                        Console.ReadKey();
                        break;

                    case "3":
                        back = true;
                        break;

                    default:
                        Console.WriteLine("Invalid option. Press any key to try again...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // --- APPOINTMENT MANAGEMENT MENU ---
        static void AppointmentManagementMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("       APPOINTMENT MANAGEMENT          ");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Create Appointment");
                Console.WriteLine("2. View All Appointments");
                Console.WriteLine("3. Back to Main Menu");
                Console.WriteLine("========================================");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter Patient ID : ");
                        string appointmentid = Console.ReadLine();


                        Console.Write("Enter Patient ID : ");
                        string patientId = Console.ReadLine();

                        Console.Write("Enter Doctor ID  : ");
                        string doctorId = Console.ReadLine();

                        Console.Write("Enter Patient Name : ");
                        string name = Console.ReadLine();


                        Console.Write("Enter Date (YYYY-MM-DD) : ");
                        DateTime date = Convert.ToDateTime(Console.ReadLine());

                        

                        Appointment a = new Appointment(appointmentid, patientId, doctorId, name, date);
                        appointmentService.CreateAppointment(a);
                        Console.WriteLine("Appointment created successfully!");
                        Console.ReadKey();
                        break;

                    case "2":
                        List<Appointment> appointments = appointmentService.ViewAllAppointments();
                        if (appointments.Count == 0)
                            Console.WriteLine("No appointments found.");
                        else
                            foreach (var appt in appointments)
                                appt.DisplayInfo();
                        Console.ReadKey();
                        break;

                    case "3":
                        back = true;
                        break;

                    default:
                        Console.WriteLine("Invalid option. Press any key to try again...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // --- MEDICAL RECORD MANAGEMENT MENU ---
        static void MedicalRecordManagementMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("      MEDICAL RECORD MANAGEMENT        ");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Add Medical Record");
                Console.WriteLine("2. View All Medical Records");
                Console.WriteLine("3. Back to Main Menu");
                Console.WriteLine("========================================");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter Patient ID     : ");
                        string patientId = Console.ReadLine();

                        Console.Write("Enter Record ID     : ");
                        string recordId = Console.ReadLine();

                        Console.Write("Enter Prescription   : ");
                        string prescription = Console.ReadLine();

                        Console.Write("Enter Notes          : ");
                        string notes = Console.ReadLine();

                        MedicalRecord record = new MedicalRecord(recordId, patientId, prescription, notes);
                        recordService.AddMedicalRecord(record);
                        Console.WriteLine("Medical record added successfully!");
                        Console.ReadKey();
                        break;

                    case "2":
                        List<MedicalRecord> records = recordService.GetAllMedicalRecord();
                        if (records.Count == 0)
                            Console.WriteLine("No medical records found.");
                        else
                            foreach (var rec in records)
                                rec.DisplayInfo();
                        Console.ReadKey();
                        break;

                    case "3":
                        back = true;
                        break;

                    default:
                        Console.WriteLine("Invalid option. Press any key to try again...");
                        Console.ReadKey();
                        break;

                }
            }
        }
    }
}
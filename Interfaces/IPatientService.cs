using System;
using System.Collections.Generic;
using System.Text;
using Midterm_Project1.Models;

namespace Midterm_Project1.Interfaces
{
    public interface IPatientService
    {
        void AddPatient(Patient P);
        List <Patient> GetAllPatients();

        Patient GetPatientById(string id);
        void UpdatePatient(Patient P);
        void DeletePatient(string id);
    }
}

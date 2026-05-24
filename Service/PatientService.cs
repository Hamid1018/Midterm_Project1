using System;
using System.Collections.Generic;
using System.Text;
using Midterm_Project1.Interfaces;
using Midterm_Project1.Models;

namespace Midterm_Project1.Service
{
    internal class PatientService : IPatientService
    {
        private readonly IPatientRepository P_repo;

        public PatientService(IPatientRepository rep)
        {
            P_repo = rep;
        }
        public void AddPatient(Patient P)
        {
            P_repo.Add(P);   
        }

        public void DeletePatient(string id)
        {
            P_repo.Delete(id);
        }

        public List<Patient> GetAllPatients()
        {
            return P_repo.GetAllPatients();
        }

        public Patient GetPatientById(string id)
        {
            return P_repo.GetById(id);
        }

        public void UpdatePatient(Patient P)
        {
            P_repo.Update(P);
        }
    }
}

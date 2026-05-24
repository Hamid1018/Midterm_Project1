using Midterm_Project1.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Midterm_Project1.Interfaces
{
    public interface IPatientRepository
    {
        void Add(Patient P);
        List<Patient> GetAllPatients();

        Patient GetById(string id);
        void Update(Patient P);

        void Delete(string id);
    }
}

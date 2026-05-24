using System;
using System.Collections.Generic;
using System.Text;
using Midterm_Project1.Interfaces;
using Midterm_Project1.Models;

namespace Midterm_Project1.Service
{
    internal class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository D_Repo;

        public DoctorService(IDoctorRepository repo)
        {
            D_Repo = repo;
            
        }

        public void AddDoctor(Doctor D)
        {
            D_Repo.Add(D);
        }
        
        public void DeleteDoctor(string id)
        {
            D_Repo.Delete(id);
        }

        public List<Doctor> GetAllDoctors()
        {
            return D_Repo.GetAll();
        }

        public Doctor GetDoctorById(string id)
        {
            return D_Repo.GetDoc(id);
        }

        public void UpdateDoctor(Doctor D)
        {
            D_Repo.Update(D);
        }
    }
}

using Midterm_Project1.Models;
using System;
using System.Collections.Generic;
using System.Text;


namespace Midterm_Project1.Interfaces
{
    public interface IDoctorRepository
    {
        void Add(Doctor D);
        List<Doctor> GetAll();
        void Update(Doctor D);
        void Delete(string id);
        Doctor GetDoc(string id);

    }
}

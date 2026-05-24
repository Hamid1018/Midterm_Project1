using System;
using System.Collections.Generic;
using System.Text;
using Midterm_Project1.Models;

namespace Midterm_Project1.Interfaces
{
    public interface IDoctorService
    {
        void AddDoctor(Doctor D);
        List<Doctor> GetAllDoctors();
        void UpdateDoctor(Doctor D);
        void DeleteDoctor(string id);
        Doctor GetDoctorById(string id);

    }
}

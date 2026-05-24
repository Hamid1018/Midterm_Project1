using System;
using System.Collections.Generic;
using System.Text;
using Midterm_Project1.Models;


namespace Midterm_Project1.Interfaces
{
    public interface IAppointmentRepository
    {

        void Create(Appointment A);
        List<Appointment> ViewAll();

        Appointment GetAppointemntByPatient(string id);
        Appointment GetAppointemntByDoctor(string id);


    }
}

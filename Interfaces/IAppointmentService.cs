using System;
using System.Collections.Generic;
using System.Text;
using Midterm_Project1.Models;

namespace Midterm_Project1.Interfaces
{
   public interface IAppointmentService
    {
        void CreateAppointment(Appointment A);
        List<Appointment> ViewAllAppointments();

        Appointment GetAppointemntByPatientId(string id);
        Appointment GetAppointemntByDoctorId(string id);


    }
}

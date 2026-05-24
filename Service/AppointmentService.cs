using System;
using System.Collections.Generic;
using System.Text;
using Midterm_Project1.Interfaces;
using Midterm_Project1.Models;

namespace Midterm_Project1.Service
{
    public class AppointmentService : IAppointmentService
    {

        private readonly IAppointmentRepository A_repo;

        public AppointmentService(IAppointmentRepository repo)
        {
            A_repo = repo;
        }

        public void CreateAppointment(Appointment A)
        {
            A_repo.Create(A);
        }

        public Appointment GetAppointemntByDoctorId(string id)
        {
            return A_repo.GetAppointemntByDoctor(id);
        }

        public Appointment GetAppointemntByPatientId(string id)
        {
            return A_repo.GetAppointemntByPatient(id);
        }

        public List<Appointment> ViewAllAppointments()
        {
            return A_repo.ViewAll();
        }
    }
}

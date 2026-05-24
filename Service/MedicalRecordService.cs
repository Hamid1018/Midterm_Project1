using System;
using System.Collections.Generic;
using System.Text;
using Midterm_Project1.Interfaces;
using Midterm_Project1.Models;


namespace Midterm_Project1.Service
{
    internal class MedicalRecordService : IMedicalRecordService
    {

        private readonly IMedicalRecordRepository M_Repo;

        public MedicalRecordService(IMedicalRecordRepository repo)
        {
            M_Repo = repo;
            
        }
        public void AddMedicalRecord(MedicalRecord MR)
        {
            M_Repo.Add(MR);
        }

        public List<MedicalRecord> GetAllMedicalRecord()
        {
            return M_Repo.GetAll();
        }

        public MedicalRecord GetMedicalRecordbypatientId(string id)
        {
            return M_Repo.GetbypatientId(id);
        }
    }
}

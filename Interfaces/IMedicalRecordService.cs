using System;
using System.Collections.Generic;
using System.Text;
using Midterm_Project1.Models;

namespace Midterm_Project1.Interfaces
{
    public interface IMedicalRecordService
    {
        void AddMedicalRecord(MedicalRecord MR);
        List<MedicalRecord> GetAllMedicalRecord();

        MedicalRecord GetMedicalRecordbypatientId(string id);

    }
}

using Midterm_Project1.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Midterm_Project1.Interfaces
{
    public interface IMedicalRecordRepository
    {
        void Add (MedicalRecord MR);
        List<MedicalRecord> GetAll();

        MedicalRecord GetbypatientId(string id);

    }
}

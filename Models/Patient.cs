using System;
using System.Collections.Generic;
using System.Text;


namespace Midterm_Project1.Models
{
     public class Patient : Person
    {
        
        public int age;
        public string disease;

        // Constructor
        public Patient(string personid, string name, int age, string disease)
            : base(personid, name)  
        {
            this.age = age;
            this.disease = disease;
        }

        // Getter & Setter for Age
        public int Age
        {
            get { return age; }
            set
            {
                if (value > 0 && value <= 150)
                    age = value;
                else
                    Console.WriteLine("Age must be between 1 and 150.");
            }
        }

        // Getter & Setter for Disease
        public string Disease
        {
            get { return disease; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    disease = value;
                else
                    Console.WriteLine("Disease cannot be empty.");
            }
        }

        // Override DisplayInfo (Polymorphism)
        public override void DisplayInfo()
        {
            Console.WriteLine("-----------------------------");
            Console.WriteLine($"Patient ID : {personid}");
            Console.WriteLine($"Name       : {Name}");
            Console.WriteLine($"Age        : {Age}");
            Console.WriteLine($"Disease    : {Disease}");
            Console.WriteLine("-----------------------------");
        }
    }
}

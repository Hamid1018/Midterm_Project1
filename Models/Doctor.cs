using System;
using System.Collections.Generic;
using System.Text;

namespace Midterm_Project1.Models
{
    public class Doctor : Person
    {
        private string specialization;

        // Constructor
        public Doctor(string personId, string name, string specialization)
            : base(personId, name)   // calls Person constructor
        {
            this.specialization = specialization;
        }

        // Getter & Setter for Specialization
        public string Specialization
        {
            get { return specialization; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    specialization = value;
                else
                    Console.WriteLine("Specialization cannot be empty.");
            }
        }

        // Override DisplayInfo (Polymorphism)
        public override void DisplayInfo()
        {
            Console.WriteLine("-----------------------------");
            Console.WriteLine($"Doctor ID      : {PersonId}");
            Console.WriteLine($"Name           : {Name}");
            Console.WriteLine($"Specialization : {Specialization}");
            Console.WriteLine("-----------------------------");
        }


    }
}

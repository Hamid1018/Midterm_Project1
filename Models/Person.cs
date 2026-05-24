using System;
using System.Collections.Generic;
using System.Text;

namespace Midterm_Project1.Models
{
    public abstract class Person
    {
        
       public  string personid;
        public string name;

        // Constructor
        public Person(string id, string name)
        {
            this.personid = id;
            this.name = name;
        }

        // Getter & Setter for Id
        public string PersonId
        {
            get { return personid; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    personid = value;
                }
                else
                {
                    Console.WriteLine("Id cannot be empty");
                }
            }
        }

        // Getter & Setter for Name
        public string Name
        {
            get { return name; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    name = value;
                else
                    Console.WriteLine("Name cannot be empty.");
            }
        }

        // Abstract method (for Polymorphism)
        public abstract void DisplayInfo();


    }
}

using System;
using System.Collections.Generic;
namespace project1
{
    internal class Program
    {
        class Employee
        {
            private int id;
            private double salary;
            //id property:
            public int Id
            {
                get { return id; }
                set { if (value > 0) id = value; }
            }
            //salary property:
            public double Salary
            {
                get { return salary; }
                set
                {
                    if (value > 0)
                        salary = value;
                }
            }

            //additional employee properties:
            public string Name { get; set; }
            public string Department { get; set; }
            // Constructor
            public Employee(int id, string name, string department, double salary)
            {
                Id = id;
                Name = name;
                Department = department;
                Salary = salary;
            }

            //create a virtual method to allow for overriding:
            public virtual void Work()
            {
                Console.WriteLine("Employee is working");
            }

            // Optional Display Method
            public void DisplayInfo()
            {
                Console.WriteLine("---------------");
                Console.WriteLine($"ID: {Id}");
                Console.WriteLine($"Name: {Name}");
                Console.WriteLine($"Department: {Department}");
                Console.WriteLine($"Salary: {Salary}");
            }
        }
        //create a developer class that inherits from employee:
        class Developer : Employee
        {
            public string ProgrammingLanguage { get; set; }

            public Developer(int id, string name, string department,
                             double salary, string programmingLanguage)
                : base(id, name, department, salary)
            {
                ProgrammingLanguage = programmingLanguage;
            }

            // Override Method
            public override void Work()
            {
                Console.WriteLine("Developer is writing code");
            }
        }

        // Derived Class: Designer
        class Designer : Employee
        {
            public string DesignTool { get; set; }

            public Designer(int id, string name, string department,
                            double salary, string designTool)
                : base(id, name, department, salary)
            {
                DesignTool = designTool;
            }

            // Override Method
            public override void Work()
            {
                Console.WriteLine("Designer is creating UI designs");
            }
        }
        static void Main(string[] args)
        {
            // Polymorphism باستخدام List<Employee>
            List<Employee> employees = new List<Employee>();
            // Create Developer Object
            Developer dev = new Developer(
                1,
                "Ali",
                "IT",
                1500,
                "C#"
            );
            // Create Designer Object
            Designer des = new Designer(
                2,
                "Sara",
                "Design",
                1200,
                "Figma"
            );
            // Add objects to list

            employees.Add(dev);
            employees.Add(des);

            // Loop through collection
            foreach (Employee emp in employees)
            {
                emp.DisplayInfo();
                emp.Work();

                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }
}

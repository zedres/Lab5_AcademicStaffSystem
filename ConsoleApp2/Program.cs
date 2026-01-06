using System;

namespace AcademicStaffSystem
{
    public class Staff
    {
        public string Name { get; set; }
        public string Department { get; set; }
        public double BaseSalary { get; set; }

        public Staff(string name, string department, double baseSalary)
        {
            Name = name;
            Department = department;
            BaseSalary = baseSalary;
        }

        public virtual double CalculateSalary() => BaseSalary;
    }

    public class Lecturer : Staff
    {
        public Lecturer(string name, string department, double baseSalary)
            : base(name, department, baseSalary) { }

        public override double CalculateSalary() => BaseSalary * 1.20;
    }

    public class Administrator : Staff
    {
        public Administrator(string name, string department, double baseSalary)
            : base(name, department, baseSalary) { }

        public override double CalculateSalary() => BaseSalary + 300;
    }

    class Program
    {
        static void Main(string[] args)
        {
            Lecturer l1 = new Lecturer("Lina", "CS", 1000);
            Lecturer l2 = new Lecturer("Omar", "SE", 1200);
            Administrator a1 = new Administrator("Ahmad", "IT", 900);
            Administrator a2 = new Administrator("Sara", "HR", 950);

            PrintStaff(l1);
            PrintStaff(l2);
            PrintStaff(a1);
            PrintStaff(a2);
        }

        static void PrintStaff(Staff s)
        {
            Console.WriteLine($"{s.Name} ({s.Department}) => Total Salary: {s.CalculateSalary()}");
        }
    }
}
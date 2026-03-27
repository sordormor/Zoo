using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sem7
{
    internal class RegularEmployee : Human
    {
        private double salary;
        public double Salary { get => this.salary;set { if (value < 0) { throw new Exception("Отрицательная зарплата("); }; this.salary = value; } }

        private DateTime date;
        public DateTime Date { get => date; set { this.date = value; } }
        public override void Say()
        {
            Console.WriteLine("Hm... What am I doing here? I don't get paid enough for this...");
        }
        public RegularEmployee(string name, DateTime date, double salary):base(name){ Salary = salary; Date = date; }
        public override string ToString()
        {
            return base.ToString() + $"He's/Her's salary is {this.salary} He/She was employed at {this.date}";
        }
        public void risesalary(double add) { this.Salary += add; }

    }
}

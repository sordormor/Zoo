using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sem7
{
    internal class Manager : RegularEmployee
    {
        private double ManagerAdd = 1000;
        public Manager(string name, DateTime date, double salary) : base(name,date, salary)
        { Salary = salary + ManagerAdd; }
        

        public override void Say()
        {
            Console.WriteLine("MMMM BUSINESS! BUSINESS, BUSINESS?");
        }
        public override string ToString()
        {
            return base.ToString();
        }
    }
}

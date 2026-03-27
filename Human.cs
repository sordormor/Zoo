using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sem7
{
    internal class Human : Animal
    {
        
        public Human(string name) : base(name,1)
        {
        }

        public override void Say()
        {
            Console.WriteLine("What do you mean <say>? Is it a prank? Why am I in cage? ");
        }
        public override string ToString()
        {
            return base.ToString() + $"Human... ";
        }
    }
}

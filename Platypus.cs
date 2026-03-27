using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sem7
{
    internal class Platypus : Animal
    {
        public Platypus(string name,double mass) : base(name, mass) { }  
        public override void Say() { Console.WriteLine("Squeak"); }
        public override string ToString()
        {
            return base.ToString() + $"PLATYPUS!!! He weights {this.mass} kg";
        }
    }
}

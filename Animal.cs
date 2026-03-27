using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sem7
{
    internal abstract class Animal
    {
        protected double mass;
        protected string name;
        public double Mass { get=>mass; set { if (value <= 0) {throw new Exception("АААААААнти животное"); };this.mass = value; } }
        public Animal(string name, double mass) 
        { 
            Mass = mass;this.name = name;
            Console.WriteLine("Animal");
        }

        public void Feed(double food) { this.mass += food * 0.01; }
        public abstract void Say();
        public override string ToString()
        {
            return $"{name} is ";
        }
    }
}

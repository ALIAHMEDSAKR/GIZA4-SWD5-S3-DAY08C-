using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentDay08
{
    abstract class GeometricShape
    {
        public double Dimension1 { get; set; }
        public double Dimension2 { get; set; }
        public abstract double CalculateArea();
        public abstract double Perimeter { get; }

        
    }

    class Triangle : GeometricShape
    {
        public override double CalculateArea()
        {
            return 0.5 * Dimension1 * Dimension2;
        }
        public override double Perimeter => Dimension1 + Dimension2 + Math.Sqrt(Dimension1 * Dimension1 + Dimension2 * Dimension2);
    }
    class Rectangle : GeometricShape
    {
        public override double CalculateArea()
        {
            return  Dimension1 * Dimension2;
        }

        public override double Perimeter => 2 * (Dimension1 + Dimension2); 

    }
}

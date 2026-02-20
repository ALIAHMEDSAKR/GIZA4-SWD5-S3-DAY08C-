using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentDay08
{
    internal class DShape : IComparable<DShape>
    {
        public string Name { get; set; }
        public double Area { get; set; }

        public int CompareTo(DShape? otherShape)
        {
            if (otherShape == null) 
                return 1;

            return this.Area.CompareTo(otherShape.Area);
        }


        public static void DemonstrateSorting()
        {
            //DShape[] shapes = 
            //{
            //    new DShape { Name = "Circle", Area = 78.5 },
            //    new DShape { Name = "Square", Area = 64 },
            //    new DShape { Name = "Rectangle", Area = 120 }
            //};


            //Console.WriteLine("Before Sorting:");
            //foreach (var shape in shapes)
            //{
            //    Console.WriteLine($"{shape.Name}: {shape.Area}");
            //}
            //Array.Sort(shapes);
            //Console.WriteLine("\nAfter Sorting:");
            //foreach (var shape in shapes)
            //{
            //    Console.WriteLine($"{shape.Name}: {shape.Area}");
            //}
        }
    }
}

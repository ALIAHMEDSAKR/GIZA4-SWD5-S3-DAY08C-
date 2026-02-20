//namespace AssignmentDay08
//{
//    /*
//     Prefer an abstract class over an interface when you want to share common state (instance variables) or provide a foundational,
//    shared implementation for closely related classes.
//    If you are building a system where multiple classes share a core identity and need a common starting point of logic,
//    an abstract class is your best tool.
//    If you are defining a specific capability that completely unrelated classes might share, use an interface.
//     */
//    //internal partial class Program

//        abstract class Shape 
//        {
//            abstract public double GetArea();


//            public void Display()
//            {
//                Console.WriteLine($"Area Of {this.GetType().Name} Is {this.GetArea()}");
//            }
//        }

//        class Rectangle : Shape
//        {
//            public double Length { get; set; }
//            public double Width { get; set; }

//            public override double GetArea()
//            {
//                return Length * Width;
//            }

//        }

//        class Circle : Shape
//        {
//            public double Radius { get; set; }
//            public override double GetArea()
//            {
//                return Math.PI * Radius * Radius;
//            }
//        }

//}



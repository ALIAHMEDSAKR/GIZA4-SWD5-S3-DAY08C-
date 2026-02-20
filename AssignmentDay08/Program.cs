namespace AssignmentDay08
{
    internal partial class Program
    {
        static void Main(string[] args)
        {
            //IVehicle car = new Car();
            //IVehicle bike = new Bike();
            //Console.WriteLine("--------------------------------");
            //Console.WriteLine("Car:");
            //car.StartEngine();
            //car.StopEngine();
            //Console.WriteLine("Bike:");
            //bike.StartEngine();
            //bike.StopEngine();
            //Console.WriteLine("--------------------------------");

            //Shape rectangle = new Rectangle { Length = 5, Width = 3 };
            //rectangle.Display();

            //Product product1 = new Product { Id = 1, Name = "Laptop", Price = 1000 };
            //Product product2 = new Product { Id = 2, Name = "Smartphone", Price = 500 };
            //Product product3 = new Product { Id = 3, Name = "Tablet", Price = 300 };

            //List<Product> products = new List<Product> { product1, product2, product3 };
            //Console.WriteLine(product1.CompareTo(product3));

            //Product.SortProductsByPrice(products);


            //Console.WriteLine("Square");
            //SquareSeries squareSeries = new SquareSeries();
            //PrintTenShapes(squareSeries);
            //Console.WriteLine("Circle");
            //CircleSeries circleSeries = new CircleSeries();
            //PrintTenShapes(circleSeries);

            //Console.WriteLine("--- Abstract Class Demonstration ---\n");


            //GeometricShape myRectangle = new Rectangle { Dimension1 = 10, Dimension2 = 5 };
            //GeometricShape myTriangle = new Triangle { Dimension1 = 3, Dimension2 = 4 };

            //DisplayShapeInfo("Rectangle", myRectangle);
            //DisplayShapeInfo("Right-Angled Triangle", myTriangle);


            DShape[] shapes =
            {
                new DShape { Name = "Circle", Area = 78.5 },
                new DShape { Name = "Square", Area = 64 },
                new DShape { Name = "Rectangle", Area = 120 }
            };

            Console.WriteLine("--- DShape Sorting Demonstration ---\n");
            int[] arrOfareas = new int[shapes.Length];
            for (int i = 0; i < shapes.Length; i++)
            {
                arrOfareas[i] = (int)shapes[i].Area;
            }
            Console.WriteLine("Areas before sorting:");
            foreach (var shape in shapes)
            {
                Console.WriteLine($"{shape.Name}: {shape.Area}");
            }
            Console.WriteLine("Areas after sorting:");
            SelectionSort(arrOfareas);
            for (int i = 0; i < shapes.Length; i++)
            {
                Console.WriteLine($"{shapes[i].Name}: {arrOfareas[i]}");
            }


        }

        public static void PrintTenShapes(IShapeSeries series)
        {
            for (int i = 1; i <= 10; i++)
            {
                series.GetNextArea();
                Console.WriteLine($"Shape {i} Area: {series.CurrentShapeArea}");
            }
        }


        static void DisplayShapeInfo(string shapeName, GeometricShape shape)
        {
            Console.WriteLine($"Shape: {shapeName}");
            Console.WriteLine($"Dimensions: {shape.Dimension1} x {shape.Dimension2}");
            Console.WriteLine($"Area: {shape.CalculateArea()}");
            Console.WriteLine($"Perimeter: {shape.Perimeter}\n");
        }


        public static void SelectionSort(int[] numbers)
        {
            int n = numbers.Length;
            for(int i = 0; i < n -1; i++)
            {
                int minIdx = i;
                for(int j = i + 1; j < n; j++)
                {
                    if (numbers[j] < numbers[minIdx])
                    {
                        minIdx = j;
                    }
                }

                int temp = numbers[i];
                numbers[i] = numbers[minIdx];
                numbers[minIdx] = temp;
            }
        }
    }

}

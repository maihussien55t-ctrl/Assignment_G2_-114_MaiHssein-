using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_G2__114_MaiHssein_
{
    internal class Circle:ICircle
    {
        public double Radius { get; set; }

        // دلوقتي Area فيها get و set
        public double Area { get; set; }

        public Circle(double radius)
        {
            Radius = radius;
            Area = Math.PI * Radius * Radius;  // نحسب المساحة ونخزنها في set
        }

        public void DisplayShapeInfo()
        {
            Console.WriteLine("Shape: Circle");
            Console.WriteLine($"Radius: {Radius}");
            Console.WriteLine($"Area: {Area:F2}");
            Console.WriteLine("-------------------");
        }
    }
}

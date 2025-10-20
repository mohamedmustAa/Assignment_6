using ConsoleApp3.SecondProject;
using ConsoleApp3.ThirdProject;
using System.Drawing;

namespace ConsoleApp3
{

    internal class Program
    {
        static void Main(string[] args)
        {
                #region firstproject
                //Point3D P = new Point3D(10, 10, 10);
                //Console.WriteLine(P.ToString());

                //Console.WriteLine("\nEnter coordinates for point P1:");
                //Point3D P1 = ReadPointFromUser();

                //Console.WriteLine("\nEnter coordinates for point P2:");
                //Point3D P2 = ReadPointFromUser();
                //if (P1 == P2)
                //    Console.WriteLine("\nP1 and P2 are equal.");
                //else
                //    Console.WriteLine("\nP1 and P2 are different.");

                // إنشاء مصفوفة نقاط
                //Point3D[] points =
                //{
                //    new Point3D(5, 2, 1),
                //    new Point3D(1, 9, 3),
                //    new Point3D(3, 4, 2),
                //    new Point3D(1, 2, 3)
                //};

                //Array.Sort(points);

                //Console.WriteLine("\nSorted points by X then Y:");
                //foreach (var pt in points)
                //    Console.WriteLine(pt);

                //// اختبار النسخ Clone
                //Point3D cloneP1 = (Point3D)P1.Clone();
                //Console.WriteLine($"\nCloned P1: {cloneP1}");
                #endregion
                #region second_project
                //double num1, num2;

                //Console.Write("Enter first number: ");
                //num1 = Convert.ToDouble(Console.ReadLine());

                //Console.Write("Enter second number: ");
                //num2 = Convert.ToDouble(Console.ReadLine());

                //Console.WriteLine("\n--- Results ---");
                //Console.WriteLine($"Addition: {Maths.Add(num1, num2)}");
                //Console.WriteLine($"Subtraction: {Maths.Subtract(num1, num2)}");
                //Console.WriteLine($"Multiplication: {Maths.Multiply(num1, num2)}");
                //Console.WriteLine($"Division: {Maths.Divide(num1, num2)}");
            #endregion
            #region ThirdProject
            //decimal price = 100m;
            //int quantity = 3;

            //Discount percentage = new PercentageDiscount(10);   // 10% discount
            //Discount flat = new FlatDiscount(50);                // $50 off
            //Discount bogo = new BuyOneGetOneDiscount();          // Buy 1 Get 1

            //Console.WriteLine("=== Discount System ===");
            //Console.WriteLine($"Price per item: ${price}");
            //Console.WriteLine($"Quantity: {quantity}\n");

            //Console.WriteLine($"{percentage.Name}: ${percentage.CalculateDiscount(price, quantity)}");
            //Console.WriteLine($"{flat.Name}: ${flat.CalculateDiscount(price, quantity)}");
            //Console.WriteLine($"{bogo.Name}: ${bogo.CalculateDiscount(price, quantity)}");
            #endregion
        }
    }
}

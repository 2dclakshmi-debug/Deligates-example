using System;

namespace Delegates_Example
{
    internal class Program
    {
        // Delegate Declaration
        public delegate void MyDelegate();

        // Addition Method
        static void Add()
        {
            Console.WriteLine("Enter First Number :");
            int a = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Second Number :");
            int b = int.Parse(Console.ReadLine());

            int c = a + b;

            Console.WriteLine("Addition Result : " + c);
        }

        // Subtraction Method
        static void Sub()
        {
            Console.WriteLine("Enter First Number :");
            int a = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Second Number :");
            int b = int.Parse(Console.ReadLine());

            int c = a - b;

            Console.WriteLine("Subtraction Result : " + c);
        }

        // Multiplication Method
        static void Mul()
        {
            Console.WriteLine("Enter First Number :");
            int a = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Second Number :");
            int b = int.Parse(Console.ReadLine());

            int c = a * b;

            Console.WriteLine("Multiplication Result : " + c);
        }

        // Division Method
        static void Div()
        {
            Console.WriteLine("Enter First Number :");
            int a = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Second Number :");
            int b = int.Parse(Console.ReadLine());

            if (b == 0)
            {
                Console.WriteLine("Division by zero is not possible");
            }
            else
            {
                int c = a / b;

                Console.WriteLine("Division Result : " + c);
            }
        }

        static void Main(string[] args)
        {
            // delegate object creation
            MyDelegate md;

            string choice = "yes";

            while (choice.ToLower() == "yes")
            {
                Console.WriteLine("\n===== Calculator Using Single Cast Delegate =====");
                Console.WriteLine("1. Addition");
                Console.WriteLine("2. Subtraction");
                Console.WriteLine("3. Multiplication");
                Console.WriteLine("4. Division");

                Console.WriteLine("Select Your Option :");
                int opt = int.Parse(Console.ReadLine());

                switch (opt)
                {
                    case 1:
                        Console.WriteLine("Delegate pointing to Addition Method");
                        md = Add;
                        md();
                        break;

                    case 2:
                        Console.WriteLine("Delegate pointing to Subtraction Method");
                        md = Sub;
                        md();
                        break;

                    case 3:
                        Console.WriteLine("Delegate pointing to Multiplication Method");
                        md = Mul;
                        md();
                        break;

                    case 4:
                        Console.WriteLine("Delegate pointing to Division Method");
                        md = Div;
                        md();
                        break;

                    default:
                        Console.WriteLine("Invalid Option");
                        break;
                }

                Console.WriteLine("\nDo You Want To Continue? YES/NO");
                choice = Console.ReadLine().ToLower();
            }

            Console.WriteLine("Program Ended");
            Console.ReadLine();
        }
    }
}
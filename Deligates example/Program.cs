using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Deligates_example
{
    internal class Program
    {
        public delegate int MyDeligate (int x,int y);
        static int Add(int x,int y)
        {
            return x + y;
        }
        static int Sub(int x, int y)
        {
            return x - y;
        }
        static int Mul(int x, int y)
        {
            return x * y;
        }
        static int Div(int x, int y)
        {
            return x / y;
        }

        static void Main(string[] args)
        {
            MyDeligate md;
            md=Add;
            Console.WriteLine("addition result is:" + md(10, 20));
            md=Sub;
            Console.WriteLine("subtraction result is :" + md(20, 10));
            md=Mul;
            Console.WriteLine("Multiplication result is :" + md(10, 20));
            md = Div;
            Console.WriteLine("division result is :"+md(20,10));
        }
    }
}

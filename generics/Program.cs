using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace generics
{
    class myclass
    {
        internal void display<T>(T a)
        {
            Console.WriteLine("value of a is: "+a);
        }
        internal void show<T>(T a,T b)
        {
            Console.WriteLine("value of a is:" + a + "value of b is:" + b);
        }
        internal void print<T,K>(T a,K b)
        {
            Console.WriteLine("value of a is: " + a + "value of b is: " + b);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass obj = new myclass();
            obj.display(10);
            obj.show<int>(10, 20);
            obj.print<int, string>(10, "hello");
        }
    }
}

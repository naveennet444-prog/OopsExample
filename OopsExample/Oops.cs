using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsExample
{
    internal class Oops
    {
        public void Meth1()
        {
            int a = 10;
            int b = 20;
            int c = a + b;
            Console.WriteLine(c);
        }
        public int Meth2(int a,int b)
        {
            int c = a + b;
            Console.WriteLine(c);
            return 100;
        }
        public string Meth3(string a,string b)
        {
            return a + b;
        }
        public double Meth4(double a, double b)
        {
            return a + b;
        }
        public bool Meth5(int a,int b)
        {
            if(a>b)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}

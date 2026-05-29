using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MANGTRUNGBINH
{
    internal class Class1
    {
        public static void Main(string[]args)
        {
            int n = int.Parse(Console.ReadLine());
            int x=int.Parse(Console.ReadLine());
            int[] a = new int[n];
            for(int i=0;i<n;i++)
            {
                int x1 = int.Parse(Console.ReadLine());
                a[i] = x1;
            }
            List<int> l = new List<int> (a);
            l.RemoveAt(x);
            foreach (int i in l) Console.Write(i + "\t");
        }
    }
}

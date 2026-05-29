using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MANGTRUNGBINH
{
    internal class bai6
    {
        public static void Main(string[]args)
        {
            int n = int.Parse(Console.ReadLine());
            int x=int.Parse(Console.ReadLine());
            int[] a = new int[n];
            int kq = 0;
            for(int i=0;i<n;i++)
            {
                int x1 = int.Parse(Console.ReadLine());
                a[i] = x1;
                if (x1 == x) kq++;
            }
            Console.WriteLine(kq);
        }
    }
}

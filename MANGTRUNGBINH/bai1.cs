using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MANGTRUNGBINH
{
    internal class bai1
    {
        static bool ngto(int x)
        {
            for(int i=2;i<=x-1;i++)
            {
                if (x % i == 0) return true;
            }
            return false;
        }
        static void xuli(ref int[]a)
        {
            bool y = false;
            for(int i=0;i<a.Length;i++) 
            {
                if (ngto(a[i]) == false)
                {
                    Console.WriteLine(a[i]);
                    y = true;
                }
            }
            if (y == false) Console.WriteLine("EMPTY");
        }
        public static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());
            int[] a = new int[n];
            for (int i = 0; i < n; i++)
            {
                int x= int.Parse(Console.ReadLine());
                a[i] = x;
            }
            xuli(ref a);
        }
    }
}

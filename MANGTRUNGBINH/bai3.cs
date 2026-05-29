using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MANGTRUNGBINH
{
    internal class bai3
    { 
        static void xuli(ref int[]a)
        {
            for(int i=0;i<a.Length-1;i++) 
            {
               for(int j=i+1;j<a.Length;j++)
                {
                    if (a[i] > a[j])
                    {
                        int t = a[i];
                        a[i]= a[j];
                        a[j] = t;
                    }
                }
            }
            foreach (int i in a) Console.Write(i + "\t");
            for (int i = 0; i < a.Length - 1; i++)
            {
                for (int j = i + 1; j < a.Length; j++)
                {
                    if (a[i] < a[j])
                    {
                        int t1 = a[i];
                        a[i] = a[j];
                        a[j] = t1;
                    }
                }
            }
            Console.WriteLine();
            foreach (int i in a) Console.Write(i + "\t");
        }
        public static void Main(string[] args)
        {
            int n=int.Parse(Console.ReadLine());
            int[] a = new int[n];
            for(int i=0;i<n;i++)
            {
                int x=int.Parse(Console.ReadLine()) ;
                a[i]=x;
            }
            xuli(ref a);
        }
    }
}

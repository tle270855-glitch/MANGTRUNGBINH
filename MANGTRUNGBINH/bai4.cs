using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MANGTRUNGBINH
{
    internal class bai4
    {
      
       public static void Main(string[]args)
        {
            int n = int.Parse(Console.ReadLine());
            int x=int .Parse(Console.ReadLine());
            int[] a = new int[n];
            bool[] a1 = new bool[10001];
            Array.Fill(a1, false);
            a1[x] = true;
            int nn = 100001;
            for (int i=0;i<n;i++)
            {
                int x1= int.Parse(Console.ReadLine());
                a[i] = x1;
                a1[a[i]] = true;
               
            }
            int vitri = 0;
            for(int i=0;i<n;i++)
            {
                if (a[i] < x && a[i + 1] > x)
                {
                    vitri = i;
                    break;
                }
            }
            List<int> l = new List<int>(a);
            l.Insert(vitri, x);
            foreach (int i in l) Console.Write(i + "\t");
        }
 

    }
}

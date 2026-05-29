using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MANGTRUNGBINH
{
    internal class bai2
    {
        static int luongchan(ref int[]a)
        {
            int kq = 0;
            foreach(int i in a) 
            {
                if(i%2==0) kq++;
            }
            return kq;
        }
        static void xuli(ref int[]a)
        {
            int y = luongchan(ref a);
            int y1 = a.Length - y;
            int[]b= new int[y];
            int[] b1 = new int[y1];
            int o = 0;
            for(int i=0;i<a.Length;i++) 
            {
                if (a[i]%2==0)
                {
                    b[o] = a[i];
                    if (o == y) break;
                    o++;
                }
            }
            int o1 = 0;
            for(int i=0 ;i<a.Length;i++)
            {
                if (a[i]%2!=0)
                {
                    b1[o1] = a[i];
                    if (o1 == y1) break;
                    o1++;
                }
            }
            foreach (int i in b) Console.Write(i+"\t");
            Console.WriteLine();
            foreach(int i in b1)Console.Write(i+"\t");
        }
        public static void Main(string[] args)
        {
            int n=int.Parse(Console.ReadLine());
            int[] a = new int[n];
            for(int i=0;i<n;i++)
            {
                int x = int.Parse(Console.ReadLine());
                a[i]=x;
            }
            xuli(ref a);
        }
    }
}


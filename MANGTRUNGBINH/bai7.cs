using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MANGTRUNGBINH
{
    internal class bai7
    {
        static void xuli(ref int[]a)
        {
            int[] b = new int[10001];
            Array.Fill(b, 0);
            for (int i = 0; i < a.Length; i++) b[a[i]]++;
            int ln = 0;
            for(int i=0;i<a.Length;i++)
            {
                if (b[a[i]] > ln) ln = b[a[i]];
            }
            for(int i=0;i<a.Length;i++)
            {
                if (b[a[i]]==ln)
                {
                    Console.Write(a[i]);
                    break;
                }
            }
        }
        public static void Main(string[] args)
        {
            int n=int.Parse(Console.ReadLine());
            int[] a = new int[n];
            
            for(int i = 0; i < n; i++)
            {
                int x = int.Parse(Console.ReadLine());
                a[i]=x;
            }
            xuli(ref a);
        }
    }
}

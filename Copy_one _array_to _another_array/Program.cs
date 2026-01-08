using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Copy_one__array_to__another_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n, m, size;
            Console.WriteLine("Enter the size of the Array : ");
            n = Convert.ToInt32(Console.ReadLine());
            int[] a = new int[n];
            Console.WriteLine("Enter the Elements of the First Array");
            for (int i = 0; i < n; i++)
            {
                a[i] = Convert.ToInt32(Console.ReadLine());
            }
            Console.WriteLine("Enter the Size of the Target Array");
            m = Convert.ToInt32(Console.ReadLine());
            int[] newArray = new int[m];
            Console.WriteLine("Enter the section of the First Array that has to be Copied ");
            size = Convert.ToInt32(Console.ReadLine());
            Array.Copy(a, newArray, size);
            Console.WriteLine("New Array With copied elements of Array");
            for (int i = 0; i < m; i++)
            {
                Console.WriteLine(newArray[i]);
            }
            Console.ReadLine();
        }
    }
}

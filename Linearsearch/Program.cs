using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linearsearch
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the size of the array:");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];
            Console.WriteLine("Enter the element:");
            for(int i = 0; i < n; i++)
            {
                arr[i] = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("Enter the target element:");
            int s = Convert.ToInt32(Console.ReadLine());
            int flag = 0;
            for(int i = 0; i < n; i++)
            {
                if (arr[i] == s)
                {
                    Console.WriteLine("Element found at index " + i);
                    flag = 1;
                    break;
                }
            }
            if(flag == 0)
            {
                Console.WriteLine("Element not found");
            }
        }
    }
}

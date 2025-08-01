using System;

namespace mssa_2._4._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Input the number of elements to be stored in the array :");
            int n = int.Parse(Console.ReadLine() ?? "0");

            int[] arr = new int[n];

            Console.WriteLine($"Input {n} elements in the array :"); 
            for (int i = 0; i < n; i++)
            {
                Console.Write($"element - {i} : ");
                arr[i] = int.Parse(Console.ReadLine() ?? "0");
            }

            int sum = 0;
            foreach (int num in arr) 
            {
                sum += num;
            }

            Console.WriteLine($"Sum of all elements stored in the array is : {sum}");
        }
    }
}

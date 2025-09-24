using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;

namespace Lab1_ComplexityTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr1 = new int[1000];
            int[] arr2 = new int[10000];
            int[] arr3 = new int[100000];

            // Filling arrays with random values
            Random rand = new Random();
            for (int i = 0; i < arr1.Length; i++) arr1[i] = rand.Next(1, 9);
            for (int i = 0; i < arr2.Length; i++) arr2[i] = rand.Next(1, 9);
            for (int i = 0; i < arr3.Length; i++) arr3[i] = rand.Next(1, 9);

            // O(1) Complexity Test
            var sw = new Stopwatch();
            sw.Start();
            FindOneValue(arr1);
            sw.Stop();
            Console.WriteLine($"O(1) with 1,000 items: {sw.ElapsedMilliseconds} ms");

            sw.Restart();
            FindOneValue(arr2);
            sw.Stop();
            Console.WriteLine($"O(1) with 10,000 items: {sw.ElapsedMilliseconds} ms");

            sw.Restart();
            FindOneValue(arr3);
            sw.Stop();
            Console.WriteLine($"O(1) with 100,000 items: {sw.ElapsedMilliseconds} ms");


            // O(n) Complexity Test

            sw.Restart();
            SumArray(arr1);  
            sw.Stop();
            Console.WriteLine($"O(n) with 1,000 items: {sw.ElapsedMilliseconds} ms");

            sw.Restart();
            SumArray(arr2);
            sw.Stop();
            Console.WriteLine($"O(n) with 10,000 items: {sw.ElapsedMilliseconds} ms");

            sw.Restart();
            SumArray(arr3);
            sw.Stop();
            Console.WriteLine($"O(n) with 100,000 items: {sw.ElapsedMilliseconds} ms");

            // O(n^2) Complexity Test
            sw.Restart();
            NestedLoop(arr1);
            sw.Stop();
            Console.WriteLine($"O(n^2) with 1,000 items: {sw.ElapsedMilliseconds} ms");

            sw.Restart();
            NestedLoop(arr2);
            sw.Stop();
            Console.WriteLine($"O(n^2) with 10,000 items: {sw.ElapsedMilliseconds} ms");

            sw.Restart();
            NestedLoop(arr3);
            sw.Stop();
            Console.WriteLine($"O(n^2) with 100,000 items: {sw.ElapsedMilliseconds} ms");

            // O(1) Complexity Method
            void FindOneValue(int[] arr)
            {
                int value = arr[999]; // Accessing a single element
            }
            // O(n) Complexity Method
            void SumArray(int[] arr)
            {
                int sum = 0;
                for (int i = 0; i < arr.Length; i++)
                {
                    sum += arr[i];
                }
            }
            // O(n^2) Complexity Method
            void NestedLoop(int[] arr)
            {
                for (int i = 0; i < arr.Length; i++)  // Nested loops
                    for (int j = 0; j < arr.Length; j++)
                    {
                        int temp = arr[i] - 1;
                    }
            }
        }
    }
}

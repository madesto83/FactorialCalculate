using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace FactorialCalculate
{
    class Program
    {
        private static Dictionary<int, long> results = new Dictionary<int, long>();
        private static readonly object lockObject = new Object();
        static void Main(string[] args)
        {
            int[] numbers = { 5, 7, 10, 12, 15 };
            List<Thread> threads = new List<Thread>();

            foreach(int num in numbers)
            {
                Thread thread = new Thread(() => CalculateFactorial(num));
                threads.Add(thread);
                thread.Start();
            }

            foreach(var tvalue in threads)
            {
                tvalue.Join();
            }

            Console.WriteLine("\nCalculated factorials");
            foreach(var value in results)
            {
                Console.WriteLine($"Factorial of {value.Key} = {value.Value}");
            }
        }

        static void CalculateFactorial(int number)
        {
            long factValue = 1;
            for(int i = 1; i <= number; i++)
            {
                factValue *= i;
            }
            lock(lockObject)
            {
                results[number] = factValue;
                Console.WriteLine($"[Thread {Thread.CurrentThread.ManagedThreadId}] Factorial of ({number}) = {factValue}");
            }
        }
    }
}

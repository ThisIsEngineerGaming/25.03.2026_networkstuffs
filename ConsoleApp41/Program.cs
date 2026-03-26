using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;

//class Program
//{
//    static void Main(string[] args)
//    {
//        string path = @"C:\Users\User\Desktop\numbers.txt";

//        string text = File.ReadAllText(path);

//        List<int> numbers = text
//            .Split(' ')
//            .Select(x => int.Parse(x))
//            .ToList();

//        var parallelNumbers = numbers.AsParallel();

//        int sum = parallelNumbers.Sum();

//        int product = parallelNumbers.Aggregate(1, (a, b) => a * b);

//        double average = parallelNumbers.Average();

//        int min = parallelNumbers.Min();

//        int max = parallelNumbers.Max();

//        int uniqueCount = parallelNumbers.Distinct().Count();

//        Console.WriteLine("Sum: " + sum);
//        Console.WriteLine("Product: " + product);
//        Console.WriteLine("Average: " + average);
//        Console.WriteLine("Min: " + min);
//        Console.WriteLine("Max: " + max);
//        Console.WriteLine("Unique count: " + uniqueCount);

//        Console.ReadLine();
//    }
//}

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter start: ");
        int start = int.Parse(Console.ReadLine());

        Console.Write("Enter end: ");
        int end = int.Parse(Console.ReadLine());

        string path = @"C:\Users\User\Desktop\table.txt";

        File.WriteAllText(path, "");

        object locker = new object();

        Parallel.For(start, end + 1, i =>
        {
            string line = "";

            for (int j = start; j <= end; j++)
            {
                line = line + (i * j) + "\t";
            }

            lock (locker)
            {
                File.AppendAllText(path, line + "\n");
            }
        });

        Console.WriteLine("Done!");
        Console.ReadLine();
    }
}
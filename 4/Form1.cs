using System;
using System.Threading;

class Program
{
    private static string sharedString = "";

    static void Main()
    {
        Console.Write("Enter num: ");
        if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0 || n > 26)
        {
            Console.WriteLine("Please enter a number from 1 to 26.");
            return;
        }

        Thread[] threads = new Thread[n];

        for (int i = 0; i < n; i++)
        {
            int index = i; 
            threads[i] = new Thread(() => AddLetter(index + 1));
            threads[i].Start();
        }

        foreach (var t in threads)
            t.Join();

        Console.WriteLine($"\nResult: {sharedString}");
    }

    static void AddLetter(int position)
    {
        char letter = (char)('a' + position - 1); 


        Thread.Sleep(new Random().Next(1, 10));

        string old = sharedString;
        sharedString = old + letter;

        Console.WriteLine($"Processing letter {position} ({letter}): {sharedString}");
    }
}
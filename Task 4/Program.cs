using System;

class Program
{
    static void Main(string[] args)
    {

        int[] favoriteNumbers = { 7, 42, 3, 18, 25 };

        Array.Sort(favoriteNumbers);
        Console.WriteLine("Array sorted in ascending order:");
        for (int i = 0; i < favoriteNumbers.Length; i++)
        {
            Console.Write(favoriteNumbers[i] + " ");
        }
        Console.WriteLine();

        Array.Reverse(favoriteNumbers);
        Console.WriteLine("Array reversed:");
        for (int i = 0; i < favoriteNumbers.Length; i++)
        {
            Console.Write(favoriteNumbers[i] + " ");
        }
        Console.WriteLine();

        int numberToFind = 18;
        int index = Array.IndexOf(favoriteNumbers, numberToFind);

        if (index != -1)
            Console.WriteLine($"Number {numberToFind} found at index {index}.");
        else
            Console.WriteLine($"Number {numberToFind} not found in the array.");
    }
}

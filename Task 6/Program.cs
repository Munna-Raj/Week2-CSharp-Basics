using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Step 1: Create a List<string> with 3 favorite fruits
        List<string> fruits = new List<string> { "Apple", "Mango", "Banana" };

        // Step 2: Add a new fruit to the list
        fruits.Add("Orange");

        // Step 3: Remove one fruit from the list
        fruits.Remove("Mango"); // Removes "Mango"

        // Step 4: Print all fruits using foreach loop
        Console.WriteLine("Fruits in the list:");
        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }

        // Step 5: Create a Dictionary<int, string> with fruit IDs and names
        Dictionary<int, string> fruitDict = new Dictionary<int, string>
        {
            { 1, "Apple" },
            { 2, "Mango" },
            { 3, "Banana" }
        };

        // Add a new entry to the dictionary
        fruitDict.Add(4, "Orange");

        // Print all key-value pairs in the dictionary
        Console.WriteLine("\nFruit Dictionary:");
        foreach (KeyValuePair<int, string> kvp in fruitDict)
        {
            Console.WriteLine("ID: " + kvp.Key + ", Fruit: " + kvp.Value);
        }
    }
}

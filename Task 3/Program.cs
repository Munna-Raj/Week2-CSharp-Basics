using System;

class Program
{
    static void Main(string[] args)
    {
        // Variables with the same name as types (with capitalization)
        byte Byte = 255;
        short Short = 32000;
        int Int = 42;
        long Long = 1000000000L;
        float Float = 3.14f;
        double Double = 3.14159;
        decimal Decimal = 100.50m;
        char Char = 'A';
        bool Bool = true;

        // Type conversions
        string intToString = Int.ToString();              // Convert integer to string
        double stringToDouble = Convert.ToDouble("3.14"); // Convert string to double

        // Print all variables
        Console.WriteLine("byte: " + Byte);
        Console.WriteLine("short: " + Short);
        Console.WriteLine("int: " + Int);
        Console.WriteLine("long: " + Long);
        Console.WriteLine("float: " + Float);
        Console.WriteLine("double: " + Double);
        Console.WriteLine("decimal: " + Decimal);
        Console.WriteLine("char: " + Char);
        Console.WriteLine("bool: " + Bool);

        // Print converted values
        Console.WriteLine("Integer 42 converted to string: " + intToString);
        Console.WriteLine("String \"3.14\" converted to double: " + stringToDouble);
    }
}

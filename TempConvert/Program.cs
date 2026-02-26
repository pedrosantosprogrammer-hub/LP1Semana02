using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        Console.Write("Temperature: ");
        double temperature = double.Parse(Console.ReadLine());

        Console.Write("Unit (C/F): ");
        string unit = Console.ReadLine().ToUpper();

    
    }
}
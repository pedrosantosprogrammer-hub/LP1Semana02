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

        double converted;

        switch (unit)
        {
            case "C":
                converted = temperature * 1.8 + 32;
                Console.WriteLine($"{temperature:F2} C = {converted:F2} F");
                Console.WriteLine($"Absolute value: {Math.Abs(converted):F2}");
                break;

            case "F":
                converted = (temperature - 32) / 1.8;
                Console.WriteLine($"{temperature:F2} F = {converted:F2} C");
                Console.WriteLine($"Absolute value: {Math.Abs(converted):F2}");
                break;

            default:
                Console.WriteLine("Invalid unit.");
                break;
        }
    }
}
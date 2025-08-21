using System;
using System.Globalization;
public class Car
{
    public string Make;
    public string Model;
    public string year;
    public void DisplayInfo()
    {
        Console.WriteLine($"Car: {Make} {Model}, Year: {year}");
    }
}
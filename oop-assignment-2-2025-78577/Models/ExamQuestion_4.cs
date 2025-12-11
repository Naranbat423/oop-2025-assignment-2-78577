using System;

namespace oop_assignment_2_2025_78577.Models;

public static class ExamQuestion_4
{
    public static void Run()
    {
        Console.WriteLine("Exam Question 4 executed.");
        Console.WriteLine(FormatAsFiveDigits(42));
        Console.WriteLine(FormatPrice(1234.5m));
    }

    public static string FormatAsFiveDigits(int number)
    {
        return number.ToString("D5");
    }

    public static string FormatPrice(decimal price)
    {
        return "€" + price.ToString("#,0.00");
    }

    public static void SampleQuestionMethod()
    {
        Console.WriteLine("SampleMethod");
    }
}
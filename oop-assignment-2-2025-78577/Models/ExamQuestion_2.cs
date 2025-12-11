using System;

namespace oop_assignment_2_2025_78577.Models;

public static class ExamQuestion_2
{
    public static void Run()
    {
        Console.WriteLine("Exam Question 2 executed.");

        Console.WriteLine("Question 2A:");
        Console.WriteLine(Divide(10, 2));  
        Console.WriteLine(Divide(10, 0)); 

        Console.WriteLine("Question 2B:");
        Console.WriteLine(ParseNumber("123")); 
        Console.WriteLine(ParseNumber("abc")); 

        Console.WriteLine("Question 2C:");
        Console.WriteLine(RegisterUser(20));  
        Console.WriteLine(RegisterUser(15));   
    }
        
    public static string Divide(int a, int b)
    {
        try
        {
            int result = a / b;
            return result.ToString();
        }
        catch (DivideByZeroException)
        {
            return "Cannot divide by 0";
        }
    }
        
    public static string ParseNumber(string input)
    {
        try
        {
            int value = int.Parse(input);
            return value.ToString();
        }
        catch (FormatException)
        {
            return "Invalid number entered.";
        }
    }
        
    public static string RegisterUser(int age)
    {
        try
        {
            if (age < 18)
            {
                throw new ArgumentOutOfRangeException("age");
            }

            return "Registration successful.";
        }
        catch (ArgumentOutOfRangeException)
        {
            return "User must be at least 18 to register.";
        }
    }
}
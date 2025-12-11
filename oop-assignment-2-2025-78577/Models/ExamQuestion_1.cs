using System;
using System.Text.RegularExpressions;

namespace oop_assignment_2_2025_78577.Models;

public static class ExamQuestion_1
{
    public static void Run()
    {
        Console.WriteLine("Exam Question 1 executed.");
            
        Console.WriteLine("Question 1A");
        Console.WriteLine(IsValidIrishMobile("0831234567")); 
        Console.WriteLine(IsValidIrishMobile("0812345678"));   

        Console.WriteLine("Question 1B");
        Console.WriteLine(GetDiscountPercentage("Silver"));  
        Console.WriteLine(GetDiscountPercentage("Bronze"));      
    }
    public static bool IsValidIrishMobile(string? input)
    {
        if (input == null)
        {
            return false;
        }

        string pattern = "^(083|085|089)[0-9]{7}$";
        return Regex.IsMatch(input, pattern);
    }
        
    public static int GetDiscountPercentage(string? level)
    {
        if (level == null)
        {
            return 0;
        }
        else
        {
            if (level == "Bronze")
            {
                return 5;
            }
            else
            {
                if (level == "Silver")
                {
                    return 10;
                }
                else
                {
                    if (level == "Gold")
                    {
                        return 15;
                    }
                    else
                    {
                        return 0;
                    }
                }
            }
        }
    }
}
using oop_assignment_2_2025_78577.Models;
using Xunit;
using Assert = Xunit.Assert;

public class Question2_Tests
{
    [Fact]
    public void Divide_ValidNumbers_ReturnsQuotient()
    {
        string result = ExamQuestion_2.Divide(10, 2);
        Assert.Equal("5", result);
    }

    [Fact]
    public void Divide_DivideByZero_ReturnsErrorMessage()
    {
        string result = ExamQuestion_2.Divide(10, 0);
        Assert.Equal("Cannot divide by 0", result);
    }
    
    [Fact]
    public void ParseNumber_ValidInput_ReturnsNumber()
    {
        string result = ExamQuestion_2.ParseNumber("123");
        Assert.Equal("123", result);
    }

    [Fact]
    public void ParseNumber_InvalidInput_ReturnsErrorMessage()
    {
        string result = ExamQuestion_2.ParseNumber("abc");
        Assert.Equal("Invalid number entered.", result);
    }
    
    [Fact]
    public void RegisterUser_Adult_ReturnsSuccess()
    {
        string result = ExamQuestion_2.RegisterUser(20);
        Assert.Equal("Registration successful.", result);
    }

    [Fact]
    public void RegisterUser_Under18_ReturnsMustBe18Message()
    {
        string result = ExamQuestion_2.RegisterUser(15);
        Assert.Equal("User must be at least 18 to register.", result);
    }
}

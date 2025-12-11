using oop_assignment_2_2025_78577.Models;
using Xunit;
using Assert = Xunit.Assert;

public class Question1A_Tests
{
    [Fact]
    public void Valid_083Number_ReturnsTrue()
    {
        Assert.True(ExamQuestion_1.IsValidIrishMobile("0831234567"));
    }

    [Fact]
    public void Valid_089Number_ReturnsTrue()
    {
        Assert.True(ExamQuestion_1.IsValidIrishMobile("0899988776"));
    }

    [Fact]
    public void Invalid_WrongPrefix_ReturnsFalse()
    {
        Assert.False(ExamQuestion_1.IsValidIrishMobile("0812345678"));
    }

    [Fact]
    public void Invalid_HasSpace_ReturnsFalse()
    {
        Assert.False(ExamQuestion_1.IsValidIrishMobile("0831234567"));
    }

    [Fact]
    public void Invalid_TooManyDigits_ReturnsFalse()
    {
        Assert.False(ExamQuestion_1.IsValidIrishMobile("08312345678"));
    }
}
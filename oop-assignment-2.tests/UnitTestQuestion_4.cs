using oop_assignment_2_2025_78577.Models;
using Xunit;
using Assert = Xunit.Assert;

public class Question4_Tests
{
    [Fact]
    public void FormatAsFiveDigits_ReturnsCorrectValue()
    {
        string result = ExamQuestion_4.FormatAsFiveDigits(42);
        Assert.Equal("00042", result);
    }

    [Fact]
    public void FormatPrice_ReturnsFormattedPrice()
    {
        string result = ExamQuestion_4.FormatPrice(1234.5m);
        Assert.Equal("€1,234.50", result);
    }
}
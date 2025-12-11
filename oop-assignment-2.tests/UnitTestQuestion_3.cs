using oop_assignment_2_2025_78577.Models;
using Xunit;
using Assert = Xunit.Assert;

public class Question3_Tests
{
    [Fact]
    public void GetProductSummary_WithRatings_ReturnsCorrectAverage()
    {
        Product laptop = new Product("Laptop", new List<int> { 5, 4, 4, 5, 3 });

        string summary = ExamQuestion_3.GetProductSummary(laptop);

        Assert.Equal("Laptop: Average Rating = 4.2", summary);
    }

    [Fact]
    public void GetProductSummary_NoRatings_ReturnsNoRatingsMessage()
    {
        Product tablet = new Product("Tablet", new List<int>());

        string summary = ExamQuestion_3.GetProductSummary(tablet);

        Assert.Equal("Tablet: No ratings available", summary);
    }

    [Fact]
    public void GetTopRatedProduct_ReturnsKeyboardAsTop()
    {
        List<Product> products = new List<Product>();
        products.Add(new Product("Laptop", new List<int> { 5, 4, 4, 5, 3 }));
        products.Add(new Product("Headphones", new List<int> { 4, 3, 5 }));
        products.Add(new Product("Keyboard", new List<int> { 5, 5, 5, 4 }));
        products.Add(new Product("Mouse", new List<int> { 3, 3, 4 }));

        Product top = ExamQuestion_3.GetTopRatedProduct(products);

        Assert.NotNull(top);
        Assert.Equal("Keyboard", top.Name);
    }
}
using System;
using System.Collections.Generic;

namespace oop_assignment_2_2025_78577.Models;

public static class ExamQuestion_3
{
    public static void Run()
    {
        Console.WriteLine("Exam Question 3 executed.");

        List<Product> products = new List<Product>();

        products.Add(new Product("Laptop", new List<int> { 5, 4, 4, 5, 3 }));
        products.Add(new Product("Headphones", new List<int> { 4, 3, 5 }));
        products.Add(new Product("Keyboard", new List<int> { 5, 5, 5, 4 }));
        products.Add(new Product("Mouse", new List<int> { 3, 3, 4 }));

        for (int i = 0; i < products.Count; i++)
        {
            Console.WriteLine(GetProductSummary(products[i]));
        }

        Product top = GetTopRatedProduct(products);
        Console.WriteLine("Top Rated Product: " + top?.Name);
    }

    public static string GetProductSummary(Product p)
    {
        if (p.Ratings == null || p.Ratings.Count == 0)
        {
            return p.Name + ": No ratings available";
        }

        int sum = 0;
        for (int i = 0; i < p.Ratings.Count; i++)
        {
            sum += p.Ratings[i];
        }

        double average = (double)sum / p.Ratings.Count;
        double rounded = Math.Round(average, 1);

        return p.Name + ": Average Rating = " + rounded.ToString("0.0");
    }

    public static Product? GetTopRatedProduct(List<Product> products)
    {
        Product? best = null;
        double bestAverage = -1;

        for (int i = 0; i < products.Count; i++)
        {
            Product current = products[i];

            if (current.Ratings == null || current.Ratings.Count == 0)
            {
                continue;
            }

            int sum = 0;
            for (int j = 0; j < current.Ratings.Count; j++)
            {
                sum += current.Ratings[j];
            }

            double average = (double)sum / current.Ratings.Count;

            if (average > bestAverage)
            {
                bestAverage = average;
                best = current;
            }
        }

        return best;
    }
}

public class Product
{
    public string Name;
    public List<int> Ratings;

    public Product(string name, List<int> ratings)
    {
        Name = name;
        Ratings = ratings;
    }
}
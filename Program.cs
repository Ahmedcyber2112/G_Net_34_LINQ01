using System;
using System.Collections.Generic;
using System.Linq;

public class Program
{
    public class Q1
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int UnitsInStock { get; set; }
    }

    public static void Main()
    {
        var ProductList = new List<Q1>
        {
            new Q1 { Name = "Chai", Category = "Beverages", Price = 18.00m, UnitsInStock = 39 },
            new Q1 { Name = "Chang", Category = "Beverages", Price = 19.00m, UnitsInStock = 17 },
            new Q1 { Name = "Aniseed Syrup", Category = "Condiments", Price = 10.00m, UnitsInStock = 13 },
            new Q1 { Name = "Ikura", Category = "Seafood", Price = 31.00m, UnitsInStock = 31 },
            new Q1 { Name = "Boston Crab Meat", Category = "Seafood", Price = 18.40m, UnitsInStock = 0 },
            new Q1 { Name = "Chef Anton's Cajun Seasoning", Category = "Condiments", Price = 22.00m, UnitsInStock = 0 },
            new Q1 { Name = "Spegesild", Category = "Seafood", Price = 12.00m, UnitsInStock = 95 }
        };

        #region Q1: Get all products from the "Seafood" category.
        var seafoodProducts = ProductList.Where(p => p.Category == "Seafood");
        foreach (var p in seafoodProducts)
            Console.WriteLine($"{p.Name}: {p.Price}");
        #endregion
        //------------------------------------------------------------------//
        #region Q2: Get a list of only the product names.
        var productNames = ProductList.Select(p => p.Name);
        foreach (var name in productNames)
            Console.WriteLine(name);
        #endregion
        //------------------------------------------------------------------//
        #region Q3: Sort all products by Price (ascending).
        var sortedByPrice = ProductList.OrderBy(p => p.Price);
        foreach (var p in sortedByPrice)
            Console.WriteLine($"{p.Name}: {p.Price}");
        #endregion
        //------------------------------------------------------------------//
        #region Q4: Get all products where Price is between 10 and 30.
        var filteredByPrice = ProductList.Where(p => p.Price >= 10 && p.Price <= 30);
        foreach (var p in filteredByPrice)
            Console.WriteLine($"{p.Name}: {p.Price}");
        #endregion
        //------------------------------------------------------------------//
        #region Q5: Get all products in stock and "Condiments" category.
        var inStockCondiments = ProductList.Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");
        foreach (var p in inStockCondiments)
            Console.WriteLine(p.Name);
        #endregion
        //------------------------------------------------------------------//
        #region Q6: Create a new anonymous type with StockStatus.
        var anonymousResult = ProductList.Select(p => new
        {
            Name = p.Name,
            Price = p.Price,
            StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
        });
        foreach (var item in anonymousResult)
            Console.WriteLine($"{item.Name} - {item.Price} - {item.StockStatus}");
        #endregion
        //------------------------------------------------------------------//
        #region Q7: Print product's name along with its position (1-based).
        var indexedProducts = ProductList.Select((p, index) => $"{index + 1}. {p.Name}");
        Console.WriteLine(string.Join(", ", indexedProducts));
        #endregion
        //------------------------------------------------------------------//
        #region Q8: Sort by Category ascending, then Price descending.
        var multiSorted = ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.Price);
        foreach (var p in multiSorted)
            Console.WriteLine($"{p.Category} | {p.Name} | {p.Price}");
        #endregion
        //------------------------------------------------------------------//
        #region Q9: Beverages category, sorted by UnitsInStock descending.
        var sortedBeverages = ProductList.Where(p => p.Category == "Beverages").OrderByDescending(p => p.UnitsInStock);
        foreach (var p in sortedBeverages)
            Console.WriteLine($"{p.Name}: {p.UnitsInStock}");
        #endregion
        //------------------------------------------------------------------//
        #region Q10: Using QUERY SYNTAX with compound from.
        // create a simple data from a customer with orders to demonstrate the query syntax with compound from.
        var Customers = new[] {
            new { CustomerID = "ALFKI", Orders = new[] { new { OrderDate = new DateTime(1998, 1, 1) }, new { OrderDate = new DateTime(1996, 5, 5) } } }
        };

        var ordersQuery = from c in Customers
                          from o in c.Orders
                          where o.OrderDate.Year >= 1997
                          select new { c.CustomerID, o.OrderDate };

        foreach (var o in ordersQuery)
            Console.WriteLine($"{o.CustomerID}: {o.OrderDate.ToShortDateString()}");
        #endregion
        //------------------------------------------------------------------//
        #region Q11: Show position number alongside ProductName.
        var posNames = ProductList.Select((p, i) => $"{i} - {p.Name}");
        foreach (var item in posNames) Console.WriteLine(item);
        #endregion
        //------------------------------------------------------------------//
        #region Q12: Sort word length and case-insensitive.
        string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
        var sortedArr = Arr.OrderBy(w => w.Length).ThenBy(w => w, StringComparer.OrdinalIgnoreCase);
        foreach (var word in sortedArr) Console.WriteLine(word);
        #endregion
        //------------------------------------------------------------------//
        #region Q13: Digits with 'i' as second letter, reversed.
        string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
        var filteredDigits = digits.Where(d => d.Length > 1 && d[1] == 'i').Reverse();
        foreach (var d in filteredDigits) Console.WriteLine(d);
        #endregion
    }
}
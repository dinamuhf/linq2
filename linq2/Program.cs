using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using System.IO;

using ASSLINQ;
using System.Security.Cryptography.X509Certificates;

namespace LINQ_Assignment
{
    class Program
    {
        static void Main(string[] args)
        {
            var products = ListGenerators.ProductList;
            var customers = ListGenerators.CustomerList;
            string[] dictWords = File.ReadAllLines("dictionary_english.txt");

            Console.WriteLine("===== Element Operators =====");
            ElementOperators(products);

            Console.WriteLine("\n===== Aggregate Operators =====");
          AggregateOperators(products, customers, dictWords);

            Console.WriteLine("\n===== Set Operators =====");
            SetOperators(products, customers);

            Console.WriteLine("\n===== Partitioning Operators =====");
            PartitioningOperators(customers);

            Console.WriteLine("\n===== Quantifiers =====");
            Quantifiers(products, dictWords);

            Console.WriteLine("\n===== Grouping Operators =====");
            GroupingOperators(dictWords);

            Console.WriteLine("\n===== Transformation Operators =====");
            TransformationOperators(products);

        }
        #region 1
        static void ElementOperators(List<Product> products)
        {
            // 1. first Product out of Stock 
            var outOfStock = products.FirstOrDefault(p => p.UnitsInStock == 0);
            Console.WriteLine($"first Product out of Stock : {outOfStock?.ProductName}");

            // 2. first product whose Price > 1000
            var expensive = products.FirstOrDefault(p => p.UnitPrice > 1000);
            Console.WriteLine($"first product whose Price > 1000: {expensive?.ProductName}");

            // 3. Retrieve the second number greater than 5 
            int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var secondGreaterThan5 = arr.Where(n => n > 5).Skip(1).FirstOrDefault();
            Console.WriteLine($" the second number greater than 5 : {secondGreaterThan5}");
        }

                #endregion

                #region 2
             
               public static void AggregateOperators(List<Product> products, List<Customer> customers, string[] dict)
                {
                    int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

                    // 1. the number of odd numbers in the array
                    var oddCount = arr.Count(n => n % 2 != 0);
                    Console.WriteLine($"odd numbers: {oddCount}");

                    // 2. اReturn a list of customers and how many orders each has.
                    var customerOrders = customers.Select(c => new { c.CustomerID, OrderCount = c.Orders.Count() });
                    foreach (var co in customerOrders)
                        Console.WriteLine($"{co.CustomerID} => {co.OrderCount} orders");

                    // 3. Return a list of categories and how many products each has
                    var categoryCount = products.GroupBy(p => p.Category)
                                                .Select(g => new { Category = g.Key, Count = g.Count() });
                    foreach (var cat in categoryCount)
                        Console.WriteLine($"{cat.Category} => {cat.Count} products");

                    // 4. Get the total of the numbers in an array.
                    Console.WriteLine($"total of the numbers: {arr.Sum()}");

                    // 5. the total number of characters of all words in dictionary
                    Console.WriteLine($"total number of characters: {dict.Sum(w => w.Length)}");

                    // 6. the shortest word 
                    Console.WriteLine($"the shortest word : {dict.Min(w => w.Length)}");

                    // 7. the longest word 
                    Console.WriteLine($"the longest word : {dict.Max(w => w.Length)}");

                    // 8. average length of the words 
                    Console.WriteLine($"average length of the words : {dict.Average(w => w.Length)}");

                    // 9. total units in stock for each product category
                    var stockPerCategory = products.GroupBy(p => p.Category)
                                                   .Select(g => new { g.Key, Stock = g.Sum(p => p.UnitsInStock) });
                    foreach (var s in stockPerCategory)
                        Console.WriteLine($"{s.Key} => {s.Stock} unit");

                    // 10. the cheapest price 
                    var minPricePerCategory = products.GroupBy(p => p.Category)
                                                      .Select(g => new { g.Key, MinPrice = g.Min(p => p.UnitPrice) });
                    foreach (var m in minPricePerCategory)
                        Console.WriteLine($"{m.Key} => {m.MinPrice}");

                    // 11. the cheapest price in each category 
                    var cheapestProducts = products.GroupBy(p => p.Category)
                                                   .SelectMany(g => {
                                                       var minPrice = g.Min(p => p.UnitPrice);
                                                       return g.Where(p => p.UnitPrice == minPrice);
                                                   });
                    foreach (var p in cheapestProducts)
                        Console.WriteLine($"the cheapest price in each {p.Category} => {p.ProductName}");

                    // 12. the most expensive price among each category's products.
                    var maxPricePerCategory = products.GroupBy(p => p.Category)
                                                      .Select(g => new { g.Key, MaxPrice = g.Max(p => p.UnitPrice) });
                    foreach (var m in maxPricePerCategory)
                        Console.WriteLine($"{m.Key} => {m.MaxPrice}");

                    // 13. the products with the most expensive price in each category.
                    var expensiveProducts = products.GroupBy(p => p.Category)
                                                    .SelectMany(g => {
                                                        var maxPrice = g.Max(p => p.UnitPrice);
                                                        return g.Where(p => p.UnitPrice == maxPrice);
                                                    });
                    foreach (var p in expensiveProducts)
                        Console.WriteLine($"the most expensive product {p.Category} => {p.ProductName}");

                    // 14. Get the average price of each category's products.
                    var avgPricePerCategory = products.GroupBy(p => p.Category)
                                                      .Select(g => new { g.Key, AvgPrice = g.Average(p => p.UnitPrice) });
                    foreach (var a in avgPricePerCategory)
                        Console.WriteLine($"{a.Key} => {a.AvgPrice}");
        }
        #endregion

        #region 3
        // ===== Set Operators =====
        public static void SetOperators(List<Product> products, List<Customer> customers)
            {
                // 1. 
                var uniqueCategories = products.Select(p => p.Category).Distinct();
                Console.WriteLine("Category :");
                foreach (var c in uniqueCategories)
                    Console.WriteLine(c);

                // 2. 
                var productLetters = products.Select(p => p.ProductName[0]);
                var customerLetters = customers.Select(c => c.CustomerName[0]);
                var unionLetters = productLetters.Union(customerLetters);
                Console.WriteLine($"first letter : {string.Join(", ", unionLetters)}");

                // 3. 
                var intersectLetters = productLetters.Intersect(customerLetters);
                Console.WriteLine($"common first letter : {string.Join(", ", intersectLetters)}");

                // 4. 
                var exceptLetters = productLetters.Except(customerLetters);
                Console.WriteLine($"first letters of product names : {string.Join(", ", exceptLetters)}");

                // 5. 
                var last3Chars = products.Select(p => p.ProductName[^3..])
                                         .Concat(customers.Select(c => c.CustomerName[^3..]));
                Console.WriteLine($"the last Three Characters : {string.Join(", ", last3Chars)}");
            }
        #endregion

        #region 4
      public  static void PartitioningOperators(List<Customer> customers)
        {
            // 1. 
            var first3Orders = customers.Where(c => c.Region == "WA")
                                        .SelectMany(c => c.Orders)
                                        .Take(3);
            Console.WriteLine("first 3 orders :");
            foreach (var o in first3Orders)
                Console.WriteLine(o.OrderID);

            // 2. 
            var skip2Orders = customers.Where(c => c.Region == "WA")
                                       .SelectMany(c => c.Orders)
                                       .Skip(2);
            Console.WriteLine("all but the first 2 orders ");
            foreach (var o in skip2Orders)
                Console.WriteLine(o.OrderID);

            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            // 3. TakeWhile
            var takeWhile = numbers.TakeWhile((n, i) => n >= i);
            Console.WriteLine($"TakeWhile: {string.Join(", ", takeWhile)}");

            // 4. SkipWhile  3
            var skipWhileDiv3 = numbers.SkipWhile(n => n % 3 != 0);
            Console.WriteLine($"SkipWhile Div3: {string.Join(", ", skipWhileDiv3)}");

            // 5. SkipWhile 
            var skipWhileLessThanIndex = numbers.SkipWhile((n, i) => n >= i);
            Console.WriteLine($"SkipWhile LessThanIndex: {string.Join(", ", skipWhileLessThanIndex)}");
        }

        #endregion

        #region 5
        static void Quantifiers(List<Product> products, string[] dict)
        {
            // 1. 
            bool hasEi = dict.Any(w => w.Contains("ei"));
            Console.WriteLine($"contain the substring 'ei' 'ei'؟ {hasEi}");

            // 2. 
            var anyOutOfStock = products.GroupBy(p => p.Category)
                                        .Where(g => g.Any(p => p.UnitsInStock == 0));
            foreach (var g in anyOutOfStock)
                Console.WriteLine($"categories that have at least one product that is out of stock.: {g.Key}");

            // 3. 
            var allInStock = products.GroupBy(p => p.Category)
                                     .Where(g => g.All(p => p.UnitsInStock > 0));
            foreach (var g in allInStock)
                Console.WriteLine($"for categories that have all of their products in stock.: {g.Key}");
        }

            #endregion

            #region 6
            // ===== Grouping Operators =====
        public  static void GroupingOperators(string[] dict)
            {
                // 1. 
                List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
                var groupByRemainder = numbers.GroupBy(n => n % 5);
                foreach (var g in groupByRemainder)
                    Console.WriteLine($" {g.Key}: {string.Join(", ", g)}");

                // 2. 
                var groupByFirstLetter = dict.GroupBy(w => w[0]);
                foreach (var g in groupByFirstLetter)
                    Console.WriteLine($"{g.Key}: {string.Join(", ", g.Take(5))}...");

                // 3. 
                string[] arr = { "from", "salt", "earn", "last", "near", "form" };
                var groupBySameChars = arr.GroupBy(w => String.Concat(w.OrderBy(c => c)));
                foreach (var g in groupBySameChars)
                    Console.WriteLine($"{g.Key}: {string.Join(", ", g)}");
            }

        #endregion

        #region 7
        // ===== Transformation Operators =====
        static void TransformationOperators(List<Product> products)
        {
            // 1. 
            var productNames = products.Select(p => p.ProductName);
            Console.WriteLine($"names of a list of products: {string.Join(", ", productNames)}");

            // 2. 
            string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            var cases = words.Select(w => new { Upper = w.ToUpper(), Lower = w.ToLower() });
            foreach (var c in cases)
                Console.WriteLine($"{c.Upper} / {c.Lower}");

            // 3. 
            var selectedProducts = products.Select(p => new { p.ProductName, Price = p.UnitPrice });
            foreach (var p in selectedProducts.Take(5))
                Console.WriteLine($"{p.ProductName} - {p.Price}");

            // 4. 
            int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var matchesIndex = arr.Select((num, index) => num == index);
            Console.WriteLine($"value of int in an array match their position in the array.: {string.Join(", ", matchesIndex)}");
            #endregion
        }

    }
}

        

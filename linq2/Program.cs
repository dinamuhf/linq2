using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using System.IO;

using ASSLINQ;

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
                #endregion
            }

        }
    }
}

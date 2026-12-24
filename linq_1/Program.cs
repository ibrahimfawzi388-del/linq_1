using System.Diagnostics.Metrics;
using System.Drawing;
using System.Xml.Linq;

namespace linq_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1
            ////1.Get all products from the "Seafood" category.Print each
            ////product's name and price
            //var res = Source.ProductList.Where(p => p.Category == "Seafood").Select(p => new { p.ProductName, p.UnitPrice });
            //foreach (var n in res)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion
            #region 2
            ////2.Get a list of only the product names from ProductList.Print
            ////each name.
            //var res = Source.ProductList.Select(p =>p.ProductName);
            //foreach (var n in res)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion
            #region 3
            ////3. Sort all products by UnitPrice (ascending). Print each
            ////product's name and price.
            //var res = Source.ProductList.OrderBy(p => p.UnitPrice).Select(p => new { p.ProductName, p.UnitPrice });
            //foreach (var n in res)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion
            #region 4
            ////4. Get all products where UnitPrice is between 10 and 30
            //var res = Source.ProductList.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);
            //foreach (var n in res)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion
            #region 5
            ////5. Get all products that are in stock (UnitsInStock > 0) and
            ////belong to the "Condiments" category.

            //var res = Source.ProductList.Where(p => p.UnitsInStock ==0 && p.Category == "Condiments");
            //foreach (var n in res)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion
            #region 6
            ////6.Create a new anonymous type with three properties:
            ////● Name → the product name
            ////● Price → the unit price
            ////● StockStatus → a string: "Available" if UnitsInStock > 0,
            ////otherwise "Out of Stock"
            ////● Print the result.

            //var res = Source.ProductList.Select(p => new {Name=p.ProductName,price= p.UnitPrice, StockStatus=p.UnitsInStock>0? "Available": "Out of Stock" });
            //foreach (var n in res)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion
            #region 7
            ////7. Print each product's name along with its position (1-based)
            ////in the list. Expected format: 1. Chai, 2. Chang, etc.

            //var res = Source.ProductList.Select((p, i) => $" {i+ 1}. {p.ProductName}");
            //foreach (var n in res)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion
            #region 8
            ////8. Sort ProductList by Category ascending, then within each
            ////category, sort by UnitPrice descending.
            //var res = Source.ProductList.OrderBy(p => p.Category)
            //                            .ThenByDescending(p => p.UnitPrice);
            //foreach (var n in res)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion
            #region 9
            ////9. Get all products from the "Beverages" category, sorted by
            ////UnitsInStock descending. Print name and stock.

            //var res = Source.ProductList.Where(p => p.Category == "Beverages").OrderByDescending(p => p.UnitsInStock).Select(p => new { Name = p.ProductName, Stock = p.UnitsInStock });
            //foreach (var n in res)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion
            #region 10
            ////10. Using QUERY SYNTAX with a compound from clause, list
            ////all orders placed in 1997 or later showing CustomerID and
            ////OrderDate
            //var res = from c in Source.CustomerList
            //          from o in c.Orders
            //          where o.OrderDate >= new DateTime(1997, 1, 1)
            //                select new
            //          {
            //              c.CustomerID,
            //              o.OrderDate
            //          };
            //foreach (var n in res)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion
            #region 11
            ////11. Show position number alongside ProductName

            //var res = Source.ProductList.Select((p, i) => $"{i}. {p.ProductName}");

            //foreach (var n in res)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion
            #region 12
            ////12. Sort first by-word length and then by a
            ////case-insensitive sort of the words in an array.
            ////String [] Arr = {"aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry"};

            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var sorted = Arr
            //    .OrderBy(word => word.Length)
            //    .ThenBy(word => word, StringComparer.OrdinalIgnoreCase);

            //foreach (string word in sorted)
            //{
            //    Console.WriteLine(word);
            //}
            #endregion
            #region 13
            //13.Create a list of all digits in the array whose second
            //letter is 'i' that is reversed from the order in the
            //original array.

            String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var res =Arr.Where(a => a[1] == 'i')
               .Reverse();
            foreach (String str in res)
            {
                Console.WriteLine(str);
            }
            #endregion
        }
    }
}

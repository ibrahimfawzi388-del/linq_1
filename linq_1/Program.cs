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
        }
    }
}

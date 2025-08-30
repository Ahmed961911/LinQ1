using System.Text.RegularExpressions;
using System.Threading;
using static ConsoleApp1.ListGenerator;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region LINQ - Element Operators


            #region Question_1
            //var result = ProductList.First((p) => p.UnitsInStock == 0);

            //Console.WriteLine(result);

            //or 

            //var result = ProductList.Where((p)=>p.UnitsInStock== 0).ToList()[0];
            //Console.WriteLine(result);
            #endregion

            #region Question_2
            //var result = ProductList.FirstOrDefault((p) => p.UnitPrice > 1000);
            //Console.WriteLine(result);

            //Null is returned by using "first or defaul" if we use only "first" itwill throw exception

            #endregion

            #region Question_3
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Where((n) => n > 5).Order().ToList()[1];

            //Console.WriteLine(result);
            #endregion

            #endregion

            #region LINQ - Aggregate Operators

            #region Question_1
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result= Arr.Where((n)=>n%2!=0).Count();
            //Console.WriteLine(result);

            #endregion

            #region Question_2
            //var customerOrderCounts = CustomerList
            //   .Select(c => new
            //   {
            //     Customer = c.CustomerName,
            //     OrderCount = c.Orders.Count()
            //   }).ToList();

            //foreach (var customer in customerOrderCounts) { Console.WriteLine(customer); }
            #endregion

            #region Question_3
            //var CategoriesProducts = ProductList.GroupBy((p) => p.Category)
            //    .Select((c) => new
            //    {
            //        Category = c.Key,
            //        ProductsCount = c.Key.Count()

            //    }
            //    );
            //foreach (var p in CategoriesProducts) { Console.WriteLine(p); }


            #endregion

            #region Question_4
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Sum();
            //Console.WriteLine(result);
            #endregion

            #region Question_5
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //var result = words.Sum(w => w.Length);
            //Console.WriteLine(result);
            #endregion

            #region Question_6
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //var result = words.MinBy(w => w.Length);
            //Console.WriteLine(result);
            #endregion

            #region Question_7
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //var result = words.MaxBy(w => w.Length).Length;
            //Console.WriteLine(result);
            #endregion

            #region Question_8
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //var result = words.Average(w => w.Length);
            //Console.WriteLine(result);
            #endregion

            #region Question_9
            //var CategoriesProducts = ProductList.GroupBy((p) => p.Category)
            //                                    .Select((c) => new
            //                                    {
            //                                        Category = c.Key,
            //                                        ProductsInStock = c.Sum(p=>p.UnitsInStock)

            //                                    }
            //                                    );

            //foreach (var p in CategoriesProducts) { Console.WriteLine(p); }
            #endregion

            #region Question_10
            //var chepeast = ProductList.GroupBy(p => p.Category)
            //                          .Select(c => new
            //                          {
            //                              Category = c.Key,
            //                              CheapestPrice = c.Select(p => p.UnitPrice).Min(),

            //                          });

            //foreach (var p in chepeast) { Console.WriteLine(p); }


            #endregion

            #region Question_11
            //var chepeast = from p in ProductList
            //               group p by p.Category into c 
            //               let MinPrice = c.Min(p=>p.UnitPrice)
            //               select new
            //               {
            //                   Category = c.Key,
            //                   CheapestProduct = c.FirstOrDefault(p => p.UnitPrice == MinPrice)
            //               };


            //foreach (var p in chepeast) { Console.WriteLine(p); }
            #endregion

            #region Question_12
            //var expensive = ProductList.GroupBy(p => p.Category)
            //                          .Select(c => new
            //                          {
            //                              Category = c.Key,
            //                              MaxPrice = c.Select(p => p.UnitPrice).Max()
            //                          });
            //foreach (var p in expensive) { Console.WriteLine(p); }
            #endregion

            #region Question_13
            //var Expensive = from p in ProductList
            //               group p by p.Category into c
            //               let MaxPrice = c.Max(p => p.UnitPrice)
            //               select new
            //               {
            //                   Category = c.Key,
            //                   CheapestProduct = c.FirstOrDefault(p => p.UnitPrice == MaxPrice)
            //               };


            //foreach (var p in Expensive) { Console.WriteLine(p); }
            #endregion

            #region Question_14
            //var Avg = ProductList.GroupBy(p => p.Category)
            //                          .Select(c => new
            //                          {
            //                              Category = c.Key,
            //                              AvgPrice = c.Select(p => p.UnitPrice).Average()
            //                          });
            //foreach (var p in Avg) { Console.WriteLine(p); }
            #endregion

            #endregion


            #region LINQ - Ordering Operators

            #region Question_1

            //var result = ProductList.OrderBy(p => p.ProductName);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Question_2
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result = Arr.OrderBy(x=>x.ToLower());

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Question_3
            //var result = ProductList.OrderByDescending(p => p.UnitsInStock);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Question_4

            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var result = Arr.OrderBy(w => w.Length).ThenBy(w => w);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Question_5
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result = Arr.OrderBy(w => w.Length).ThenBy(w => w.ToLower());

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Question_6
            //var result = ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Question_7
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result = Arr.OrderBy(w => w.Length).ThenByDescending(w => w.ToLower());

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Question_8
            //string[] arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var result = arr.Where(word => word.Length > 1 && word[1] == 'i').Reverse();

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #endregion

            #region LINQ – Transformation Operators

            #region Question_1
            //var result = ProductList.Select((p) => p.ProductName);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Question_2
            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            //var result = words.Select(x => new
            //{
            //    upper = x.ToUpper(),
            //    lower = x.ToLower(),
            //}
            //);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Question_3

            //var result = ProductList.Select((p) => new
            //{
            //    p.ProductName,
            //    p.ProductID,
            //    price=p.UnitPrice

            //}
            //);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Question_4

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };


            //var result = Arr.Select((x, i) => x == i);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Question_5
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };

            //var result = numbersA.SelectMany((a) => numbersB
            //                     .Where((b) => b > a)
            //                     .Select((b) => (A: a , B: b)));

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.A} is less than {item.B}");
            //}
            #endregion

            #region Question_6
            //var result = CustomerList.SelectMany((c) => c.Orders
            //                          .Where(o => o.Total<500));

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Question_7
            //var result = CustomerList.SelectMany((c) => c.Orders)
            //                          .Where((o) => o.OrderDate.Year >= 1998);




            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #endregion
        }
    }
}

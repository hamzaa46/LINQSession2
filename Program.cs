    using static LINQSession2.ListGenerator;
namespace LINQSession2 

    {
    internal class Program
        {
        static void Main(string[] args)
        {
            #region Elements Operators
            #region 1. Get first Product out of Stock 


            //var Result = ProductsList.Where(p=>p.UnitsInStock==0).First();
            //Console.WriteLine(Result);
            #endregion

            #region 2. Return the first product whose Price > 1000, unless there is no match, in which case null is returned.

            //var Result = ProductsList.FirstOrDefault(p => p.UnitPrice > 1000);
            //Console.WriteLine(Result);
            #endregion

            #region 3. Retrieve the second number greater than 5 

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var Result = Arr.Where(n => n > 5).ElementAt(1);

            //Console.WriteLine(Result);
            #endregion
            #endregion

            #region Aggregation Operators
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            #region 1. Uses Count to get the number of odd numbers in the array

            //var Result = Arr.Count(x => x % 2 == 1);
            //Console.WriteLine(Result);
            #endregion

            #region 2. Return a list of customers and how many orders each has.

            //var Result = CustomersList.Select(c => new { c.CustomerName, OrderCount = c.Orders.Count() });
            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"Customer ID: {item.CustomerName}, Order Count: {item.OrderCount}");
            //}

            #endregion

            #region 3.Return a list of categories and how many products each has


            //var Result = ProductsList.Select(c => new
            //{
            //    CategoryName = c.Category,
            //    ProductCount =c.UnitsInStock.ToString().Count()
            //});
            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"Category Name: {item.CategoryName}, Product Count: {item.ProductCount}");
            //}

            #endregion

            #region 4. Get the total of the numbers in an array.

            //var Result = Arr.Sum();
            //Console.WriteLine(Result);
            #endregion

            string[] words = File.ReadAllLines("dictionary_english.txt");
            #region 5.Get the total number of characters of all words in dictionary_english.txt
            //(Read dictionary_english.txt into Array of String First).

            //var Result = words.Sum(word => word.Length);
            //Console.WriteLine(Result);

            #endregion

            #region 6. Get the length of the shortest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

            //var Result = words.Min(word => word.Length);
            //Console.WriteLine(Result);
            #endregion

            #region 7. Get the length of the longest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

            //var Result = words.Max(word => word.Length);
            //Console.WriteLine(Result);

            #endregion

            #region 8. Get the average length of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

            //var Result = words.Average(word => word.Length);
            //Console.WriteLine(Result);
            #endregion

            #endregion

            #region LINQ - Ordering Operators

            #region 1. Sort a list of products by name

            //var Result = ProductsList.OrderBy(x => x.ProductName);
            //foreach (var x in Result)
            //{
            //    Console.WriteLine(x);
            //}
            #endregion

            #region 2-Uses a custom comparer to do a case-insensitive sort of the words in an array.

            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //Array.Sort(Arr, StringComparer.OrdinalIgnoreCase);
            //var Result = Arr.OrderBy(x => x, StringComparer.OrdinalIgnoreCase);

            //foreach (var x in Arr)
            //{
            //    Console.WriteLine(x);
            //}
            #endregion

            #region 3-Sort a list of products by units in stock from highest to lowest.
            //var Result = ProductsList.OrderByDescending(X => X.UnitsInStock);
            //foreach (var x in Result)
            //{
            //    Console.WriteLine(x);
            //}
            #endregion

            #region 4-Sort a list of digits, first by length of their name, and then alphabetically by the name itself.

            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};

            //var Result = Arr.OrderBy(x => x.Length).ThenBy(x => x);
            //foreach (var x in Result)
            //{
            //    Console.WriteLine(x);
            //}
            #endregion

            #region 5. Sort first by-word length and then by a case-insensitive sort of the words in an array.
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var Result = Arr.OrderBy(x => x.Length).ThenBy(x => x, StringComparer.OrdinalIgnoreCase);
            //foreach (var x in Result)
            //{
            //    Console.WriteLine(x);
            //}

            #endregion

            #region 6. Sort a list of products, first by category, and then by unit price, from highest to lowest.

            //var Result = ProductsList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            //foreach (var x in Result)
            //{
            //    Console.WriteLine(x);
            //}



            #endregion

            #region 7. Sort first by-word length and then by a case-insensitive descending sort of the words in an array.
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var Result = Arr.OrderBy(x => x.Length).ThenByDescending(x => x, StringComparer.OrdinalIgnoreCase);
            //foreach (var x in Result)
            //{
            //    Console.WriteLine(x);
            //}
            #endregion

            #region 8. Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.

            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};

            //var Result = Arr.Where(x => x[1] == 'i').Reverse().ToList();
            //foreach (var x in Result)
            //{
            //    Console.WriteLine(x);
            //}

            #endregion

            #endregion

            #region LINQ – Transformation Operators

            #region 1. Return a sequence of just the names of a list of products.

            //var Result = ProductsList.Select(p => p.ProductName);
            //foreach (var x in Result)
            //{
            //    Console.WriteLine(x);
            //}

            #endregion

            #region 2. Produce a sequence of the uppercase and lowercase versions of each word in the original array (Anonymous Types).
            //String[] word = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            //var Result = word.Select(x => new { UpperCase = x.ToUpper(), LowerCase = x.ToLower() });
            //foreach (var x in Result)
            //{
            //    Console.WriteLine(x);
            //}

            #endregion

            #region 3. Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.

            //var Result = ProductsList.Select(p => new
            //{
            //    p.ProductID,
            //    p.ProductName,
            //    p.Category,
            //    Price = p.UnitPrice,
            //    p.UnitsInStock
            //});
            //foreach (var x in Result)
            //{
            //    Console.WriteLine(x);
            //}

            #endregion

            # region 4. Determine if the value of int in an array matches their position in the array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Select((value, index) => new
            //{
            //    Value = value,
            //    IsMatch = value == index
            //});
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Value} => {item.IsMatch}");
            //}

            #endregion




            #endregion
        }

    }
}


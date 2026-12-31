

using System;
using System.Collections.Generic;
using System.Linq;


namespace LinqWithList 
{
    internal class Program
    {
        static void Main(string[] argus)
        {
            List<int> ListNumbers = new List<int> { 1, 2, 3, 4, 5,-6,-7,-8,-9 };



            // aggregate funcation with list 

            Console.WriteLine($"Sum Numbers         : {ListNumbers.Sum()}");
            Console.WriteLine($"Average Numbers     : {ListNumbers.Average()}");
            Console.WriteLine($"Count Numbers       : {ListNumbers.Count()}");
            Console.WriteLine($"Min Numbers         : {ListNumbers.Min()}");
            Console.WriteLine($"Sum Numbers         : {ListNumbers.Max()}");

            // filter data 

            var NegitiveNumber = ListNumbers.Where(Number => Number < 0);


            // iteration items using short statment 

            ListNumbers.ForEach(Number => Console.WriteLine(Number));

            // order items ascending 
            Console.WriteLine(string.Join(", ", ListNumbers.OrderBy(Number => Number)));
            // order items Descending 
            Console.WriteLine(string.Join(", ", ListNumbers.OrderByDescending(Number => Number)));
        }
    }
}
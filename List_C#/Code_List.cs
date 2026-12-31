
using System;

using System.Collections.Generic;


// List In C# is Generic Collections => Store Only The Data Type . 
// Don't Need To Boxing and Un Boxing Concept . 


namespace List
{
    internal class Program
    {
        static void Main(string[] argus)
        {
            List<int> ListNumber = new List<int>();

            // insert Items to list 
            ListNumber.Add(1);
            ListNumber.Add(2);
            ListNumber.Add(3);

            //insert item to specific index 

            ListNumber.Insert(2, 50);

            // insert range from items 

            ListNumber.InsertRange(3, new List<int> { 10, 20, 30 });


            // to iteration Items 

            for (int Index = 0; Index < ListNumber.Count; Index++)
            {
                Console.WriteLine(ListNumber[Index]);
            }

            foreach (int Number in ListNumber)
            {
                Console.WriteLine(Number);
            }

            // to updating data using indexing 

            ListNumber[1] = 100;

            // to access data using index 

            Console.WriteLine(ListNumber[0]);
            Console.WriteLine(ListNumber[1]);

            // remove item from list 

            ListNumber.Remove(1);

            // remove item using specific indexing 

            ListNumber.RemoveAt(1);

            // remove range item therefore condition

            ListNumber.RemoveAll(Item => Item % 2 == 0);

            // clear all items 

            ListNumber.Clear();

            // store list 

            ListNumber.Sort();

            // to rverse item 

            ListNumber.Reverse();

            // contains function to check exisitence of item 

            Console.WriteLine(ListNumber.Contains(4));

            // Exists => check exisitence of item therefore condition 

            Console.WriteLine(ListNumber.Exists(Number => Number % 2 == 0));

            // find the one item therefore condition 

            Console.WriteLine(ListNumber.Find(Number => Number < 0));

            // find all items therefore condition 

            Console.WriteLine(ListNumber.FindAll(Number => Number < 0));

            // any => return true or false : check any item in list therefore condition 

            Console.WriteLine(ListNumber.Any(Number => Number > 10));


            


        }
    }
}
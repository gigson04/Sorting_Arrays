using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Sorting_Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Sorting Machine :)");

            //Get a positive integer from user
            Console.Write("Enter a number that you want to input: ");
            int n;
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
            {
                Console.WriteLine("Please enter a positive integer.");
            }

            //Read the number into a list
            List<int> numbers = new List<int>();
            Console.WriteLine($"Enter {n} intigers: ");

            //Use a loop to read n numbers from the user
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Enter number {i+1}: ");
                int num;
                while (!int.TryParse(Console.ReadLine(), out num))
                {
                    Console.WriteLine($"Invalid input. Please enter {i+1} number again.");
                }
                numbers.Add(num);
            }

            //Calculate the sum of the numbers
            int sume = numbers.Sum();

            //Sort the numbers in ascending order
            List<int> ascending = new List<int>(numbers);
            ascending.Sort();

            //Sort the numbers in descending order
            List<int> descending = new List<int>(numbers);       
            descending.Reverse();

            //Display the results
            Console.WriteLine($"The sum of the numbers is: {sume}");
            Console.WriteLine("Numbers in ascending order: " + string.Join(", ", ascending));
            Console.WriteLine("Numbers in descending order: " + string.Join(", ", descending));
            Console.WriteLine("Press any key to exit...");
        }
    }
}
//This code can calculate the sum of a list of numbers,
//sort them in ascending and descending order, and display the results to the user.
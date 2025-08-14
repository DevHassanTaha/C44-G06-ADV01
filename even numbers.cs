using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11
{
    public class even_numbers
    {
        public static List<int> evennumbers(List<int> arr)
        {
            List<int> evenNumbers = new List<int>();
            foreach (int number in arr)
            {
                if (number % 2 == 0)
                {
                    evenNumbers.Add(number);
                }
            }
            //Console.WriteLine("Even numbers in the array:");
            //foreach (int evenNumber in evenNumbers)
            //{
            //    Console.WriteLine(evenNumber);
            //}
            return evenNumbers;


        }
    }
}

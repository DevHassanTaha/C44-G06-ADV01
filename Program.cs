using System.Collections;

namespace ConsoleApp11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Range
            Range<int> range = new Range<int>(1, 10);
            Console.WriteLine(range.IsInRange(5));
            Console.WriteLine(range.IsInRange(0));
            Console.WriteLine(range.Length()); 
            #endregion

                
            Console.WriteLine("======================================");
            Console.WriteLine("======================================");
            Console.WriteLine("======================================");

            
            #region Reversre
            ArrayList list = new ArrayList { 1, 1, 2, 3, 4, "djhdj", "jkfjgk", 34563.34, 433 };

            Reverse.ReverseList(list);
            foreach (var item in list)
            {
                Console.WriteLine(item);
            }
            #endregion

                
            Console.WriteLine("======================================");
            Console.WriteLine("======================================");
            Console.WriteLine("======================================");

            
            #region evenmumbers
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            List<int> evenNumbers = even_numbers.evennumbers(numbers);
            Console.WriteLine("Even numbers in the array:");
            foreach (int evenNumber in evenNumbers)
            {
                Console.WriteLine(evenNumber);
            }
            #endregion

                
            Console.WriteLine("======================================");
            Console.WriteLine("======================================");
            Console.WriteLine("======================================");

            
            #region FixedSizeList
            FixedSizeList<int> List = new FixedSizeList<int>(5);
            List.Add(1);
            List.Add(2);
            List.Add(3);
            List.Add(4);
            List.Add(5);
            var foundItem = List.Get(3);
            Console.WriteLine(foundItem); 
            #endregion

        }
    }
}

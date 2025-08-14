
using System;
using System.Collections;   
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11
{
    public static class Reverse
    {
        public static void ReverseList(ArrayList arr)
        {
            int start = 0;
            int end = arr.Count - 1;

            while (start < end)
            {
                object temp = arr[start]; 
                arr[start] = arr[end];
                arr[end] = temp;

                start++;
                end--;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11
{
    public class FixedSizeList<T>
    {
        private T[] Items;
        private int Count;
        private int Capacity;

        public FixedSizeList(int capacity)
        {
            Capacity = capacity;
            Items = new T[capacity];
            Count = 0;
        }

        public void Add(T item)
        {
            if (Count >= Capacity)
            {
                Console.WriteLine("count more than capacity");
                return;
            }
            Items[Count] = item;
            Count++;
            
        }

        public T Get(int index)
        {
            if (index < 0 || index >= Count)
                Console.WriteLine("index is not found");
            return Items[index];
        }
    }
}


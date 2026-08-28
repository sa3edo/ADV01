using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADV01.GenericClass
{
    internal class Helper<T>
    {
        public void Swap(ref T first, ref T second)
        {
            T temp = first;
            first = second;
            second = temp;
        }

        public static T FindMax<T>(T[] items) where T : IComparable<T>
        {
            if (items is not null && items.Length > 0)
            {
                T max = items[0];
                foreach (T item in items)
                {
                    if (item.CompareTo(max) > 0)
                    
                        max = item;
                  
                }

                return max;
            }
            return default;
        }

    }
}

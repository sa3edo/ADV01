using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADV01.GenericClass
{
    public class SafeList<T>
    {
        T[] arr = new T[5];
         public T Get(int index)=> (index >= 0 && index < arr.Length )? arr[index] : default;
        
    }
}

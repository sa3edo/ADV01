using System.Numerics;
using System.Security.Cryptography.X509Certificates;

namespace ADV01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Q1: What is a generic class? Why use generics ?

            //reusable class that can handle different data types . 
            //using GENERICS for [Reusability , Type Safety , Cleaner Code]

            //Q2 : Write a generic class Container<T> with Add and Get methods.
            #region Q02
            //    public class Container<T>
            //{

            //    private T _item;

            //    public void Add(T item) => _item = item;
            //    public T Get() => _item;



            //} 
            #endregion



            //Q3:What are multiple type parameters? Write Pair<TKey, TValue>.
            // allow define multiple types
            #region Q03
            //        public class Pair<TKey, TValue>
            //{
            //    public TKey Key;
            //    public TValue Value;
            //} 
            #endregion

            //Q4: What is a generic method? Write Swap < T > method.
            #region Q04
            //            public void Swap(ref T first, ref T second)
            //{
            //    T temp = first;
            //    first = second;
            //    second = temp;
            //} 
            #endregion
            //Q5: Write a generic method FindMax < T > that finds maximum value
            #region Q05
            //            public static T FindMax<T>(T[] items) where T : IComparable<T>
            //{
            //    if (items is not null && items.Length > 0)
            //    {
            //        T max = items[0];
            //        foreach (T item in items)
            //        {
            //            if (item.CompareTo(max) > 0)

            //                max = item;

            //        }

            //        return max;
            //    }
            //    return default;
            //} 
            #endregion
            //Q6: What is a generic interface? Write IRepository<T>.
            #region Q06
            //        public interface IRepository<T>
            //{

            //} 
            #endregion
            //Q7: What is the 'struct' constraint? Write an example.
            // condition that ensures the type argument is a value type.
            #region Q07
            //PublicKey class MaxValue<T> where T : struct{} 
            #endregion

            //Q8: What is the 'class' constraint? Write an example.
            // // condition that ensures the type argument is a reference type.
            #region Q08
            // public class Repository<T> where T : class {} 
            #endregion


            //Q9: What is the 'new()' constraint? Write an example.
            //Ensures the type argument has a public parameterless constructor
            //class Factory<T> where T : new() { public T Create() => new T(); }

            //Q10:  What is the interface constraint? Write an example.
            //Ensures the type implements a specific interface
            //class Logger<T> where T : IComparable<T> { }

            //Q11: What is the base class constraint? Write an example.
            //Ensures the type inherits from a specific base class.
            //class Manager<T> where T : Employee { }

            //Q12: How do you apply multiple constraints? Write an example.
            //class Base<T> where T : class, IComparable<T>, new() { }
            // it can be class constraint or struct not both


            //Q13: What does the 'default' keyword do in generics?
            //Returns the default value of the type parameter
            //[null for reference types, zero / false for value types].

            //Q14: Write a SafeList < T > that returns default when the index is invalid.
            #region Q14
            //        public class SafeList<T>
            //{
            //    T[] arr = new T[5];
            //    public T Get(int index) => (index >= 0 && index < arr.Length) ? arr[index] : default;

            //} 
            #endregion
            //Q15: What is covariance? Explain the 'out' keyword.
            //the type parameter restricted to use as output parameter only

            //Q16: What is contravariance? Explain the 'in' keyword.
            //the type parameter restricted to use as input parameter only

            //Q17: What is the difference between covariance and contravariance?
            //Covariance deals with safe outputs 
            //Contravariance deals with safe inputs



            //Q18: How do static members work in generic types?
            //A separate instance of the static member is created for each type

            //Q19: How can you inherit from a generic class?
            //class MyList : List<int> => Concrete type
            //class IntList<T>: List<T> => Generic

            //Q20: Complete Exercise -Create a generic Cache < TKey, TValue>with Add, Get, Remove, Contains, and expiration support.
            // in cache.cs
        }
    }
}

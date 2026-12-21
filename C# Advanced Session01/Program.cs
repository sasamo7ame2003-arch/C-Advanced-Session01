using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C__Advanced_Session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1
            //Q1: What is a generic class? Why use generics?
            //Generic Class is a class that can work with different data types using a type parameter
            //We use Generics to achieve code reusability and type safety.
            #endregion

            #region Question2
            ////Q2: Write a generic class Container<T> with Add and Get  methods
            //Container<int> obj = new Container<int>();

            //obj.Add(100);

            //Console.WriteLine(obj.Get());


            #endregion
            #region Question3
            //Q3:What are multiple type parameters? Write Pair<TKey,TValue >.


            //A generic class can have more than one type parameter
            Pair<int, string> obj = new Pair<int, string>(23,"mostafa");
      
           Console.WriteLine(obj.Key);
            Console.WriteLine(obj.Value);
            #endregion
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    public class Pair<T> 
    {
        public T Value { get; set; }

        public Pair()
        {
            Value = default(T);
        }
        //public T Value { get; set; }

        //public Pair(T value)
        //{
        //    Value = value;
        //}
        //public void Display(T item)
        //{
        //    item.Add();
        //}
        //public T Create()
        //{
        //    return new T();
        //}


        //public T Value { get; set; }

        //public Pair(T value)
        //{
        //    Value = value;
        //}




        //public TKey Key { get; set; }



        //public TValue Value { get; set; }


        //public Pair (TKey key, TValue value)
        //{
        //    Key = key;
        //    Value = value;
        //}



        //public static void Swap <T>(ref T x, ref T y)
        //{
        //    T Temp = x;
        //    x = y;
        //    y= Temp;

        //}

        //public static void printArray<T> (T[] array)
        //{
        //   foreach (T item in array) 
        //        Console.WriteLine (item);
        //}


        //public static T FindMax <T>  (T[] items) where T : IComparable<T>
        //{
        //    T max = items[0];
        //    foreach (T item in items)
        //    {
        //        if(item.CompareTo(max)>0)
        //            max= item;
        //    }
        //    return max;

        //}

        //public int id { get; set; }
        //public string name { get; set; }
        //public decimal price { get; set; }

        //public Pair(int id, string name, decimal price)
        //{
        //    this.id = id;
        //    this.name = name;
        //    this.price = price;
        //}


        //public override string ToString()
        //{
        //    return $" {id}  {name}  {price}";
        //}


    }
}

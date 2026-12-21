using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    internal  class Pair 
    {
    

        //public TKey Key { get; set; }
      

   
        //public TValue Value { get; set; }
        

        //public Pair (TKey key, TValue value)
        //{
        //    Key = key;
        //    Value = value;
        //}



        public static void Swap <T>(ref T x, ref T y)
        {
            T Temp = x;
            x = y;
            y= Temp;

        }

        
    }
}

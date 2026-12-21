using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    public struct Container : IRepository
    {
        public int Id;
        public string Name;

        public void Add()
        {
            Console.WriteLine($"{Id} - {Name}");
        }
    }
}   

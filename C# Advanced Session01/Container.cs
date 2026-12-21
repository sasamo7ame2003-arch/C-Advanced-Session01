using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    internal class Container : IRepository<Container>
    {
        //public T Value { get; set; }

        //public void Add(T value)
        //{
        //    Value = value;
        //}

        //public T Get()
        //{
        //    return Value;
        //}

        private readonly List<Container> pairss = new();

        public void Add(Container item)
        {
            pairss.Add(item);
        }

        public void Delete(Container item)
        {
            pairss.Remove(item);
        }

        public IEnumerable<Container> GetAll()
        {
            return pairss;
        }

        public void Update(Container item)
        {
            Console.WriteLine("Update");
        }
    }
}
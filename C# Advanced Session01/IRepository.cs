using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    internal interface IRepository<T>
    {
        
        void Add(T item);
        IEnumerable<T> GetAll();
    
        void Update(T item);
        void Delete(T item);
    }
}

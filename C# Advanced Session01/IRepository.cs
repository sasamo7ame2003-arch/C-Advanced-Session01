using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    public interface IRepository <out T>
    {

       
        
            T GetItem();
        

        //void Add();

        //void Add(T item);
        //IEnumerable<T> GetAll();

        //void Update(T item);
        //void Delete(T item);
    }
}

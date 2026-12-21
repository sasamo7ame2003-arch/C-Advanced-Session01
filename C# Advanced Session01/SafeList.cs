using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    public class SafeList<T>
    {
        private List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public T GetItem(int index)
        {
            if (index >= 0 && index < items.Count)
            {
                return items[index];
            }

            return default(T);
        }
    }
}

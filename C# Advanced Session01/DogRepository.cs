using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    public class DogRepository : IRepository <Dog>
    {
        public Dog GetItem()
        {
            return new Dog();
        }
    }
}

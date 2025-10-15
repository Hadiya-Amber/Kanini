using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    public class Items<T> where T : IPrintable
    {
        private List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public void DisplayAll()
        {
            foreach (var item in items)
                item.printDetails();
        }

        public List<T> GetAll() => items;

      
    }
}

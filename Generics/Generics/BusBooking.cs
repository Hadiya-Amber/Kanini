using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics
{
    internal class BusBooking<T> : IBooking<T>
    {
        private List<T> bookings = new List<T>();

        public void Add(T item)
        {
            bookings.Add(item);
        }

        public List<T> GetAll()
        {
            return bookings;
        }
    }
}
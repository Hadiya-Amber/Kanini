using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics
{
    internal interface IBooking<T>
    {
        void Add(T item);
        List<T> GetAll();
    }
}
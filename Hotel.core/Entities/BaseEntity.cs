using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.core.Entities
{
    public class BaseEntity<T>
    {
        public T id { get; set; }
    }
}

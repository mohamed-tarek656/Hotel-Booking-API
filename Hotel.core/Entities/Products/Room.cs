using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.core.Entities.Products
{
    public class Room:BaseEntity<int>
    {
        public string RoomNumber { get; set; }

        public string Type { get; set; }

        public decimal Price { get; set; }

        public int Capacity { get; set; }

        public string ImageUrl { get; set; }

        public bool IsAvailable { get; set; }
        public ICollection<Booking> Bookings { get; set; }=new HashSet<Booking>();
    }
}

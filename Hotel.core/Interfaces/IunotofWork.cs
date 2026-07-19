using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.core.Interfaces
{
    public interface IunotofWork
    {
        public IRoomRepository Room { get; }
        public IUserRepository User { get; }
        public IBookingRepository Booking { get; }
    }
}

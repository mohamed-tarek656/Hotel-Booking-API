using Hotel.core.Interfaces;
using Hotel.Infratructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Infratructure.Repositories
{
    public class UnitofWork : IunotofWork
    {
        private readonly AppDbContext _context;
        public IRoomRepository Room { get; }

        public IUserRepository User { get; }

        public IBookingRepository Booking { get; }
        public UnitofWork(AppDbContext context)
        {
            this._context = context;
            Booking = new BookingRepository(_context);
            Room = new RoomRepository(_context);
            User = new UserRepository(_context);
        }
    }
}

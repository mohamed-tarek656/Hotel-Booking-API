using Hotel.core.Entities.Products;
using Hotel.core.Interfaces;
using Hotel.Infratructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infratructure.Repositories
{
    public class BookingRepository : GenericRepository<Booking>, IBookingRepository
    {
        private readonly AppDbContext _context;

        public BookingRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Booking?> GetWithUserAndRoomAsync(int id)
        {
            return await _context.Set<Booking>()
                .Include(b => b.User)
                .Include(b => b.Room)
                .FirstOrDefaultAsync(b => b.id == id);
        }
    }
}

using Hotel.core.Entities.Products;

namespace Hotel.core.Interfaces
{
    public interface IBookingRepository : IGenericRepository<Booking>
    {
        Task<Booking?> GetWithUserAndRoomAsync(int id);
    }
}

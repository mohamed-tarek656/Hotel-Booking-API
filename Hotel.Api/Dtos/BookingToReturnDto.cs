namespace Hotel.Api.Dtos
{
    public class BookingToReturnDto
    {
        public int Id { get; set; }

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public decimal TotalPrice { get; set; }

        public string Status { get; set; }

        public string UserName { get; set; }

        public string UserEmail { get; set; }

        public string RoomNumber { get; set; }
    }
}

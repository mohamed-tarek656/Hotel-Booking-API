namespace Hotel.Api.Dtos
{
    public class UpdateBookingDto
    {
        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public decimal TotalPrice { get; set; }

        public string Status { get; set; }
    }
}

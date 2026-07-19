namespace Hotel.Api.Dtos
{
    public class CreateRoomDto
    {
        public string RoomNumber { get; set; }

        public string Type { get; set; }

        public decimal Price { get; set; }

        public int Capacity { get; set; }

        public string ImageUrl { get; set; }

        public bool IsAvailable { get; set; }
    }
}

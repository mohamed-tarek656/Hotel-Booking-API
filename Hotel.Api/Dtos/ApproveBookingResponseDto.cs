namespace Hotel.Api.Dtos
{
    public class ApproveBookingResponseDto
    {
        public string Message { get; set; } = string.Empty;
        public bool EmailSent { get; set; }
        public string? EmailTo { get; set; }
        public string? EmailMessage { get; set; }
    }
}

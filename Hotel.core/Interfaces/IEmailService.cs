using Hotel.core.Models;

namespace Hotel.core.Interfaces
{
    public interface IEmailService
    {
        bool IsConfigured { get; }

        Task<EmailSendResult> SendBookingApprovedAsync(
            string toEmail,
            string userName,
            string roomNumber,
            DateTime checkIn,
            DateTime checkOut,
            decimal totalPrice);
    }
}

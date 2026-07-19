using Hotel.Api.Dtos;
using Hotel.core.Entities.Products;
using Hotel.core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly IunotofWork _unitOfWork;
        private readonly IEmailService _emailService;
        private readonly ILogger<BookingsController> _logger;

        public BookingsController(
            IunotofWork unitOfWork,
            IEmailService emailService,
            ILogger<BookingsController> logger)
        {
            _unitOfWork = unitOfWork;
            _emailService = emailService;
            _logger = logger;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAllBookings()
        {
            var bookings = await _unitOfWork.Booking
                .GetAllAsync(x => x.User, x => x.Room);

            var result = bookings.Select(b => new BookingToReturnDto
            {
                Id = b.id,

                CheckInDate = b.CheckInDate,

                CheckOutDate = b.CheckOutDate,

                TotalPrice = b.TotalPrice,

                Status = b.Status,

                UserName = b.User.Name,

                UserEmail = b.User.Email,

                RoomNumber = b.Room.RoomNumber
            });

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookingById(int id)
        {
            var booking = await _unitOfWork.Booking
                .GetByIdAsync(id, x => x.User, x => x.Room);

            if (booking == null)
                return NotFound();

            return Ok(booking);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBooking(CreateBookingDto dto)
        {
            var booking = new Booking
            {
                CheckInDate = dto.CheckInDate,

                CheckOutDate = dto.CheckOutDate,

                TotalPrice = dto.TotalPrice,

                Status = dto.Status,

                UserId = dto.UserId,

                RoomId = dto.RoomId
            };

            await _unitOfWork.Booking.AddAsync(booking);

            return Ok(booking);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBooking(int id, UpdateBookingDto dto)
        {
            var booking = await _unitOfWork.Booking.GetByIdAsync(id);

            if (booking == null)
                return NotFound();

            booking.CheckInDate = dto.CheckInDate;

            booking.CheckOutDate = dto.CheckOutDate;

            booking.TotalPrice = dto.TotalPrice;

            booking.Status = dto.Status;

            await _unitOfWork.Booking.UpdateAsync(booking);

            return Ok(booking);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBooking(int id)
        {
            await _unitOfWork.Booking.DeleteAsync(id);

            return Ok("Booking Deleted Successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("approve/{id}")]
        public async Task<IActionResult> ApproveBooking(int id)
        {
            var booking = await _unitOfWork.Booking.GetWithUserAndRoomAsync(id);

            if (booking == null)
            {
                return NotFound("Booking not found");
            }

            if (booking.User == null || booking.Room == null)
            {
                return BadRequest("Booking is missing user or room data");
            }

            booking.Status = "Approved";

            await _unitOfWork.Booking.UpdateAsync(booking);

            var emailResult = await _emailService.SendBookingApprovedAsync(
                booking.User.Email,
                booking.User.Name,
                booking.Room.RoomNumber,
                booking.CheckInDate,
                booking.CheckOutDate,
                booking.TotalPrice);

            if (!emailResult.Success)
            {
                _logger.LogWarning(
                    "Booking {BookingId} approved but email to {Email} failed: {Error}",
                    id,
                    booking.User.Email,
                    emailResult.ErrorMessage);
            }

            return Ok(new ApproveBookingResponseDto
            {
                Message = "Booking approved successfully",
                EmailSent = emailResult.Success,
                EmailTo = booking.User.Email,
                EmailMessage = emailResult.Success
                    ? "Approval email sent to the guest."
                    : emailResult.ErrorMessage
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("reject/{id}")]
        public async Task<IActionResult> RejectBooking(int id)
        {
            var booking = await _unitOfWork.Booking.GetByIdAsync(id);

            if (booking == null)
            {
                return NotFound();
            }

            booking.Status = "Rejected";

            await _unitOfWork.Booking.UpdateAsync(booking);

            return Ok("Booking Rejected");
        }
    }
}

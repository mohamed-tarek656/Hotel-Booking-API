using Hotel.Api.Dtos;
using Hotel.core.Entities.Products;
using Hotel.core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Hotel.Api.Controllers
{

    [Authorize]
    
    [ApiController]
    [Route("api/[controller]")]

    public class RoomsController : ControllerBase
    {
        private readonly IunotofWork _unitOfWork;

        public RoomsController(IunotofWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllRooms()
        {
            var rooms = await _unitOfWork.Room.GetAllAsync();

            return Ok(rooms);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRoomById(int id)
        {
            var room = await _unitOfWork.Room.GetByIdAsync(id);

            if (room == null)
                return NotFound();

            return Ok(room);
        }
        [HttpPost]
        public async Task<IActionResult> CreateRoom(CreateRoomDto dto)
        {
            var room = new Room
            {
                RoomNumber = dto.RoomNumber,
                Type = dto.Type,
                Price = dto.Price,
                Capacity = dto.Capacity,
                ImageUrl = dto.ImageUrl,
                IsAvailable = dto.IsAvailable
            };

            await _unitOfWork.Room.AddAsync(room);

            return Ok(room);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoom(int id, UpdateRoomDto dto)
        {
            var room = await _unitOfWork.Room.GetByIdAsync(id);

            if (room == null)
                return NotFound();

            room.RoomNumber = dto.RoomNumber;
            room.Type = dto.Type;
            room.Price = dto.Price;
            room.Capacity = dto.Capacity;
            room.ImageUrl = dto.ImageUrl;
            room.IsAvailable = dto.IsAvailable;

            await _unitOfWork.Room.UpdateAsync(room);

            return Ok(room);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoom(int id)
        {
            await _unitOfWork.Room.DeleteAsync(id);

            return Ok("Room Deleted Successfully");
        }
    }
}

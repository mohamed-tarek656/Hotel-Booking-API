using Hotel.Api.Dtos;
using Hotel.core.Entities.Products;
using Hotel.core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IunotofWork _unitOfWork;

        public UsersController(IunotofWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        //[HttpGet]
        //public async Task<IActionResult> GetAllUsers()
        //{
        //    var users = await _unitOfWork.User.GetAllAsync();

        //    return Ok(users);
        //}

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _unitOfWork.User.GetAllAsync();

            var result = users.Select(u => new UserToReturnDto
            {
                Id = u.id,
                Name = u.Name,
                Email = u.Email,
                Role = u.Role
            });
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _unitOfWork.User.GetByIdAsync(id);

            if (user == null)
                return NotFound();

            return Ok(user);
        }
        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserDto dto)
        {
            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Password = dto.Password,
                Role = dto.Role
            };

            await _unitOfWork.User.AddAsync(user);

            return Ok(user);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, UpdateUserDto dto)
        {
            var user = await _unitOfWork.User.GetByIdAsync(id);

            if (user == null)
                return NotFound();

            user.Name = dto.Name;
            user.Email = dto.Email;
            user.Password = dto.Password;
            user.Role = dto.Role;

            await _unitOfWork.User.UpdateAsync(user);

            return Ok(user);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            await _unitOfWork.User.DeleteAsync(id);

            return Ok("User Deleted Successfully");
        }

    }
}

using Infrastructure.DTOs.User;
using Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace seduTask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public UsersController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool descending = false,
        [FromQuery] string? filter = null)
        {
            if (pageSize > 100 || pageSize < 1 || pageNumber < 1)
                return BadRequest("Invalid pagination parameters.");

            var (users, totalCount) = await _userRepository.GetUsersAsync(pageNumber, pageSize, sortBy, descending, filter);

            var response = new UsersResponseDto
            {
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                Users = users.Select(u => new UserDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    RegistrationDate = u.RegistrationDate
                })
            };

            return Ok(response);
        }
    }
}

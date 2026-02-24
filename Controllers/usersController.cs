using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Support_Ticket_Management.DTOs;
using Support_Ticket_Management.Models;

namespace Support_Ticket_Management.Controllers
{
    [Route("/[controller]")]
    [Authorize(Roles = "MANAGER")]
    [ApiController]
    public class usersController : ControllerBase
    {
        private readonly TicketSystemContext _context;

        public usersController(TicketSystemContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.Users
            .Include(u => u.Role)
            .Select(u => new UserResponseDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                Created_At = (DateTime)u.CreatedAt,
                Role = new RoleDto
                {
                    Id = u.Role.Id,
                    Name = u.Role.Name
                }
            })
            .ToListAsync();

            return Ok(users);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserDto model)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == model.Email);

            if (existingUser != null)
                return BadRequest("Email already exists");

            var role = await _context.Roles
                .FirstOrDefaultAsync(r => r.Name == model.Role.ToUpper());
            if (role == null)
                return BadRequest("Invalid role. Allowed: MANAGER, SUPPORT, USER");

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(model.Password);

            var user = new User
            {
                Name = model.Name,
                Email = model.Email,
                Password = hashedPassword,
                RoleId = role.Id,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(CreateUser), new { id = user.Id },
            new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
               
                Role = new RoleDto
                {
                    Id = role.Id,
                    Name = role.Name
                },
                Created_At = user.CreatedAt,
            });
        }

    }
}

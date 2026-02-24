using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Support_Ticket_Management.DTOs;
using Support_Ticket_Management.Models;

[Route("/[controller]")]
[ApiController]
[Authorize]
public class TicketsController : ControllerBase
{
    private readonly TicketSystemContext _context;

    public TicketsController(TicketSystemContext context)
    {
        _context = context;
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetTickets()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        var userRole = User.FindFirst(ClaimTypes.Role).Value;

        var query = _context.Tickets
            .Include(t => t.CreatedByNavigation).ThenInclude(u => u.Role)
            .Include(t => t.AssignedToNavigation).ThenInclude(u => u.Role)
            .AsQueryable();
        if (userRole == "SUPPORT")
        {
            query = query.Where(t => t.AssignedTo == userId);
        }
        else if (userRole == "USER")
        {
            query = query.Where(t => t.CreatedBy == userId);
        }
        var tickets = await query.Select(t => new TicketResponseDto
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            Status = t.Status,
            Priority = t.Priority,
            Created_At = (DateTime)t.CreatedAt,

            Created_By = new UserResponseDto
            {
                Id = t.CreatedByNavigation.Id,
                Name = t.CreatedByNavigation.Name,
                Email = t.CreatedByNavigation.Email,
                Created_At = t.CreatedByNavigation.CreatedAt,
                Role = new RoleDto
                {
                    Id = t.CreatedByNavigation.Role.Id,
                    Name = t.CreatedByNavigation.Role.Name
                }
            },
            Assigned_To = t.AssignedToNavigation == null ? null : new UserResponseDto
            {
                Id = t.AssignedToNavigation.Id,
                Name = t.AssignedToNavigation.Name,
                Email = t.AssignedToNavigation.Email,
                Created_At = t.AssignedToNavigation.CreatedAt,
                Role = new RoleDto
                {
                    Id = t.AssignedToNavigation.Role.Id,
                    Name = t.AssignedToNavigation.Role.Name
                }
            }

        }).ToListAsync();

        return Ok(tickets);
    }


    [HttpPost]
    [Authorize(Roles = "USER,MANAGER")]
    public async Task<IActionResult> CreateTicket(CreateTicketDto model)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null)
            return Unauthorized();
        var ticket = new Ticket
        {
            Title = model.Title,
            Description = model.Description,
            Priority = model.Priority.ToUpper(),
            Status = "OPEN",
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow,
            AssignedTo = null
        };

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        var createdTicket = await _context.Tickets
            .Include(t => t.CreatedByNavigation).ThenInclude(u => u.Role)
            .Include(t => t.AssignedToNavigation).ThenInclude(u => u.Role)
            .FirstOrDefaultAsync(t => t.Id == ticket.Id);

        var response = new TicketResponseDto
        {
            Id = createdTicket.Id,
            Title = createdTicket.Title,
            Description = createdTicket.Description,
            Status = createdTicket.Status,
            Priority = createdTicket.Priority,
            Created_At = (DateTime)createdTicket.CreatedAt,

            Created_By = new UserResponseDto
            {
                Id = createdTicket.CreatedByNavigation.Id,
                Name = createdTicket.CreatedByNavigation.Name,
                Email = createdTicket.CreatedByNavigation.Email,
                Created_At = createdTicket.CreatedByNavigation.CreatedAt,
                Role = new RoleDto
                {
                    Id = createdTicket.CreatedByNavigation.Role.Id,
                    Name = createdTicket.CreatedByNavigation.Role.Name
                }
            },

            Assigned_To = null
        };

        return Ok(response);
    }


    [HttpPatch("{id}/assign")]
    [Authorize(Roles = "MANAGER,SUPPORT")]
    public async Task<IActionResult> AssignTicket(int id, AssignTicketDto model)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null)
            return NotFound("Ticket not found");
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == model.Assigned_To);
        if (user == null)
            return BadRequest("Assigned user not found");
        ticket.AssignedTo = model.Assigned_To;
        await _context.SaveChangesAsync();
        return Ok(new { message = "Ticket assigned successfully" });
    }


    [HttpPatch("{id}/status")]
    [Authorize(Roles = "MANAGER,SUPPORT")]
    public async Task<IActionResult> UpdateTicketStatus(int id, UpdateStatusDto model)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null)
            return NotFound("Ticket not found");
        var allowedStatuses = new[] { "OPEN", "IN_PROGRESS", "RESOLVED", "CLOSED" };
        if (!allowedStatuses.Contains(model.Status.ToUpper()))
            return BadRequest("Invalid status value");
        ticket.Status = model.Status.ToUpper();
        await _context.SaveChangesAsync();
        return Ok(new { message = "Ticket status updated successfully" });
    }


    [HttpDelete("{id}")]
    [Authorize(Roles = "MANAGER")]
    public async Task<IActionResult> DeleteTicket(int id)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null)
            return NotFound("Ticket not found");
        _context.Tickets.Remove(ticket);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Ticket deleted successfully" });
    }
}
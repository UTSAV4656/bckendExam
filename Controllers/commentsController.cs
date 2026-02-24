using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Support_Ticket_Management.DTOs;
using Support_Ticket_Management.Models;

[Route("")]
[ApiController]
[Authorize]
public class CommentsController : ControllerBase
{
    private readonly TicketSystemContext _context;

    public CommentsController(TicketSystemContext context)
    {
        _context = context;
    }

    private bool IsAuthorized(Ticket ticket, int userId, string role)
    {
        if (role == "MANAGER")
            return true;

        if (role == "SUPPORT" && ticket.AssignedTo == userId)
            return true;

        if (role == "USER" && ticket.CreatedBy == userId)
            return true;

        return false;
    }

    [HttpPost("tickets/{id}/comments")]
    public async Task<IActionResult> AddComment(int id, CreateCommentDto model)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        var userRole = User.FindFirst(ClaimTypes.Role).Value;

        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null) {
            return NotFound("Ticket not found"); }
        if (!IsAuthorized(ticket, userId, userRole)) { 
            return Forbid(); }
        var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null) {
            return Unauthorized(); }
        var comment = new TicketComment
        {
            TicketId = id,
            UserId = userId,
            Comment = model.Comment,
            CreatedAt = DateTime.UtcNow
        };
        _context.TicketComments.Add(comment);
        await _context.SaveChangesAsync();
        var response = new CommentResponseDto
        {
            Id = comment.Id,
            Comment = comment.Comment,
            Created_At = comment.CreatedAt,
            User = new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Created_At = user.CreatedAt,
                Role = new RoleDto
                {
                    Id = user.Role.Id,
                    Name = user.Role.Name
                }
            }
        };
        return Ok(response);
    }

    [HttpGet("tickets/{id}/comments")]
    public async Task<IActionResult> GetComments(int id)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        var userRole = User.FindFirst(ClaimTypes.Role).Value;
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null) { 
            return NotFound("Ticket not found"); }
        if (!IsAuthorized(ticket, userId, userRole)) { 
            return Forbid(); }
        var comments = await _context.TicketComments
            .Include(c => c.User).ThenInclude(u => u.Role).Where(c => c.TicketId == id).Select(c => new CommentResponseDto
            {
                Id = c.Id,
                Comment = c.Comment,
                User = new UserResponseDto
                {
                    Id = c.User.Id,
                    Name = c.User.Name,
                    Email = c.User.Email,
                    Role = new RoleDto
                    {
                        Id = c.User.Role.Id,
                        Name = c.User.Role.Name
                    },Created_At = c.User.CreatedAt
                },Created_At = c.CreatedAt,
            }).ToListAsync();
        return Ok(comments);
    }

    [HttpPatch("comments/{id}")]
    public async Task<IActionResult> EditComment(int id, UpdateCommentDto model)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        var userRole = User.FindFirst(ClaimTypes.Role).Value;

        var comment = await _context.TicketComments.FindAsync(id);
        if (comment == null)
            return NotFound("Comment not found");

        if (comment.UserId != userId && userRole != "MANAGER")
            return Forbid();

        comment.Comment = model.Comment;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Comment updated successfully" });
    }

    [HttpDelete("comments/{id}")]
    public async Task<IActionResult> DeleteComment(int id)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        var userRole = User.FindFirst(ClaimTypes.Role).Value;

        var comment = await _context.TicketComments.FindAsync(id);
        if (comment == null)
            return NotFound("Comment not found");

        if (comment.UserId != userId && userRole != "MANAGER")
            return Forbid();

        _context.TicketComments.Remove(comment);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Comment deleted successfully" });
    }
}
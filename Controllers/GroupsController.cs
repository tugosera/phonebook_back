using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using phonebook_back.Data;
using phonebook_back.Models;
using System.Security.Claims;

namespace phonebook_back.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class GroupsController : ControllerBase
{
    private readonly PhonebookContext _context;

    public GroupsController(PhonebookContext context)
    {
        _context = context;
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Group>>> GetGroups()
    {
        var userId = GetUserId();
        return await _context.Groups
            .Include(g => g.Contacts)
            .Where(g => g.UserId == userId)
            .ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Group>> PostGroup(Group group)
    {
        group.UserId = GetUserId();
        _context.Groups.Add(group);
        await _context.SaveChangesAsync();
        return CreatedAtAction("GetGroups", new { id = group.Id }, group);
    }
    
    [HttpPost("{id}/contacts/{contactId}")]
    public async Task<IActionResult> AddContactToGroup(int id, int contactId)
    {
        var userId = GetUserId();
        var group = await _context.Groups.Include(g => g.Contacts).FirstOrDefaultAsync(g => g.Id == id);
        if (group == null) return NotFound("Group not found");
        if (group.UserId != userId) return Forbid();

        var contact = await _context.Contacts.FindAsync(contactId);
        if (contact == null) return NotFound("Contact not found");
        if (contact.UserId != userId) return Forbid(); // Can only add own contacts

        if (!group.Contacts.Contains(contact))
        {
            group.Contacts.Add(contact);
            await _context.SaveChangesAsync();
        }
        
        return Ok();
    }
}

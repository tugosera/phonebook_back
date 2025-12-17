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
public class ContactsController : ControllerBase
{
    private readonly PhonebookContext _context;

    public ContactsController(PhonebookContext context)
    {
        _context = context;
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Contact>>> GetContacts()
    {
        var userId = GetUserId();
        
        // Get IDs of contacts shared with this user
        var sharedContactIds = await _context.SharedResources
            .Where(s => s.TargetUserId == userId && s.ResourceType == "Contact")
            .Select(s => s.ResourceId)
            .ToListAsync();
        
        // Return contacts owned by user OR shared with user
        return await _context.Contacts
            .Include(c => c.Details)
            .Where(c => c.UserId == userId || sharedContactIds.Contains(c.Id))
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Contact>> GetContact(int id)
    {
        var userId = GetUserId();
        var contact = await _context.Contacts
            .Include(c => c.Details)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (contact == null) return NotFound();

        if (contact.UserId != userId)
        {
            var isShared = await _context.SharedResources
                .AnyAsync(s => s.ResourceType == "Contact" && s.ResourceId == id && s.TargetUserId == userId);
            if (!isShared) return Forbid();
        }

        return contact;
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<Contact>>> Search(string q)
    {
        var userId = GetUserId();
        if (string.IsNullOrWhiteSpace(q)) return new List<Contact>();

        return await _context.Contacts
            .Include(c => c.Details)
            .Where(c => c.UserId == userId && 
                (c.FirstName.Contains(q) || c.LastName.Contains(q) || c.Details.Any(d => d.Value.Contains(q))))
            .ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Contact>> PostContact(Contact contact)
    {
        contact.UserId = GetUserId();
        // Ensure details don't carry IDs if they are new (simple handling)
        foreach (var d in contact.Details) d.Id = 0;
        
        _context.Contacts.Add(contact);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetContact", new { id = contact.Id }, contact);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutContact(int id, Contact contact)
    {
        if (id != contact.Id) return BadRequest();
        var userId = GetUserId();
        
        // Check ownership
        var existing = await _context.Contacts.FindAsync(id);
        if (existing == null) return NotFound();
        if (existing.UserId != userId) return Forbid();

        // Update fields
        existing.FirstName = contact.FirstName;
        existing.LastName = contact.LastName;
        // Updating details is more complex (remove old, add new, update existing). 
        // For simple CRUD, we might expect the client to manage details separately or replace all.
        // Let's doing naive "Details replace" logic if Details are sent? 
        // Or simpler: just update basic info here, separate endpoint for details?
        // Let's stick to basic info update here to keep it simple, or full replace if EF Core tracks it.
        // EF Core Detached update is tricky. Let's just update names.
        
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteContact(int id)
    {
        var userId = GetUserId();
        var contact = await _context.Contacts.FindAsync(id);
        if (contact == null) return NotFound();
        if (contact.UserId != userId) return Forbid();

        _context.Contacts.Remove(contact);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // Detail management endpoints could be added for granularity
    [HttpPost("{id}/details")]
    public async Task<IActionResult> AddDetail(int id, ContactDetail detail)
    {
        var userId = GetUserId();
        var contact = await _context.Contacts.FindAsync(id);
        if (contact == null) return NotFound();
        if (contact.UserId != userId) return Forbid();

        detail.ContactId = id;
        _context.ContactDetails.Add(detail);
        await _context.SaveChangesAsync();
        return Ok(detail);
    }
}

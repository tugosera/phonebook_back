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
public class SharingController : ControllerBase
{
    private readonly PhonebookContext _context;

    public SharingController(PhonebookContext context)
    {
        _context = context;
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    public async Task<IActionResult> ShareResource(ShareRequest request)
    {
        var ownerId = GetUserId();
        var targetUser = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.TargetUsername);
        if (targetUser == null) return NotFound("Target user not found");
        
        if (request.ResourceType == "Contact")
        {
            var exists = await _context.Contacts.AnyAsync(c => c.Id == request.ResourceId && c.UserId == ownerId);
            if (!exists) return Forbid();
        }
        else if (request.ResourceType == "Group")
        {
            var exists = await _context.Groups.AnyAsync(g => g.Id == request.ResourceId && g.UserId == ownerId);
            if (!exists) return Forbid();
        }
        else
        {
            return BadRequest("Invalid ResourceType");
        }
        
        var share = new SharedResource
        {
            OwnerId = ownerId,
            TargetUserId = targetUser.Id,
            ResourceId = request.ResourceId,
            ResourceType = request.ResourceType
        };
        
        _context.SharedResources.Add(share);
        await _context.SaveChangesAsync();
        return Ok("Shared successfully");
    }
}

public class ShareRequest
{
    public string TargetUsername { get; set; } = string.Empty;
    public int ResourceId { get; set; }
    public string ResourceType { get; set; } = "Contact";
}

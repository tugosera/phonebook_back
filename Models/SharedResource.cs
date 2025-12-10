namespace phonebook_back.Models;

public class SharedResource
{
    public int Id { get; set; }
    public int OwnerId { get; set; }
    public int TargetUserId { get; set; }
    public int ResourceId { get; set; }
    public string ResourceType { get; set; } = string.Empty; // "Contact" or "Group"
}

using System.Text.Json.Serialization;

namespace phonebook_back.Models;

public class Contact
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    
    public int UserId { get; set; }
    [JsonIgnore]
    public User? User { get; set; }
    
    public List<ContactDetail> Details { get; set; } = new();
    
    [JsonIgnore]
    public List<Group> Groups { get; set; } = new();
}

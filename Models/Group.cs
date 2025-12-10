using System.Text.Json.Serialization;

namespace phonebook_back.Models;

public class Group
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    
    public int UserId { get; set; }
    [JsonIgnore]
    public User? User { get; set; }
    
    public List<Contact> Contacts { get; set; } = new();
}

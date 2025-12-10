using System.Text.Json.Serialization;

namespace phonebook_back.Models;

public class ContactDetail
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty; // "Email", "Phone", "Telegram", "Address"
    public string Value { get; set; } = string.Empty;
    
    public int ContactId { get; set; }
    [JsonIgnore]
    public Contact? Contact { get; set; }
}

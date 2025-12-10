namespace phonebook_back.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "User"; // "User" or "Anonymous"
    
    public List<Contact> Contacts { get; set; } = new();
    public List<Group> Groups { get; set; } = new();
}

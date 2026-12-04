namespace ProductStore.Models;

public class User
{
    public int Id { get; set; }
    public string name { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "User";
    public int age { get; set; } = 20;
    public string Gender { get; set; } = "Male";
}

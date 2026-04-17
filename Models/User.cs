using CustomerManagement.Models;

public class User
{
    public string Username { get; set; } // Key
    public string Password { get; set; }
    public string FullName { get; set; }
    public DateTime DateOfBirth { get; set; }

    // Navigation Property (Optional but good for EF)
    public ICollection<Customer> Customers { get; set; }
}

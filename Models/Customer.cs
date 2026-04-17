namespace CustomerManagement.Models
{
    public class Customer
    {
        public int CustomerId { get; set; } // Key
        public string CustomerName { get; set; }
        public string Location { get; set; }
        public string Contact { get; set; }

        // Foreign Key
        public string Username { get; set; }
        public User User { get; set; }
    }
}

namespace CustomerManagement.DTOs
{
    public class CustomerDto
    {
        public int? CustomerId { get; set; } // Nullable for Insert
        public string CustomerName { get; set; }
        public string Location { get; set; }
        public string Contact { get; set; }
        // Foreign Key
        public string Username { get; set; }
        public User User { get; set; }
    }
}

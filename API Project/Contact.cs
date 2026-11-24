namespace API_Project
{
    public enum Status
    {
        active,
        inactive
    }
    public class Contact
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public Status StatusUser { get; set; } = Status.active;   
    }
}

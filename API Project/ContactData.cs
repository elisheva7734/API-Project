namespace API_Project
{
    public class ContactData
    {
        public static List<Contact> contacts = 
        [
            new Contact 
            { 
                Id = "1", 
                FirstName = "John", 
                LastName = "Doe", 
                Email = "John1234@gmail.com", 
                Phone = "1234567890", 
                StatusUser = Status.active 
            },
            new Contact
            {
                Id = "2",
                FirstName = "Jane",
                LastName = "Doe",
                Email = "Jane123@gmail.com",
                Phone = "0987654321",
                StatusUser = Status.inactive
            },
            new Contact
            {
                Id = "3",
                FirstName = "Bob",
                LastName = "Smith",
                Email = "Bob123@gmail.com",
                Phone = "0987654321",
                StatusUser = Status.active
            },
            new Contact
            {
                Id = "4",
                FirstName = "Alice",
                LastName = "Johnson",
                Email = "Alice123@gmail.com",
                Phone = "0987654321",
                StatusUser = Status.inactive
            }

        ];

    }
}

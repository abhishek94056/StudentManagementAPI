namespace StudentManagementAPI.Models
{     //like entity class
    public class Student
    {
        public int Id { get; set; }        // Primary Key
        public string Name { get; set; }
        public string Email { get; set; }
        public string Course { get; set; }
    }
}

// C# properties look public, but they work like private variables with getters and setters.

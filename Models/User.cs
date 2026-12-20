namespace GymManagementSystem.Models
{
    // User model; required-field and uniqueness checks are handled in Forms/Data before DB operations.
    public class User
    {
        public int Id { get; set; } //We use properties with get and set to control how data is read and updated.
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public string Gender { get; set; }
        public bool IsActive { get; set; }

        public override string ToString()
        {
            return FullName;
        }
    }
}

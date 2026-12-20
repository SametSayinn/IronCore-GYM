namespace GymManagementSystem.Models
{
    // Workout entity; non-empty input validation and completion error handling reside in Forms.
    public class Workout //"The Workout class is like a blueprint, and instantiation creates a real object that we fill with actual data."
    {
        public int Id { get; set; } //We use properties with get and set to control how data is read and updated.
        public int MemberId { get; set; }
        public int TrainerId { get; set; }
        public string Title { get; set; }
        public string Exercises { get; set; }
        public DateTime AssignedDate { get; set; }
        public bool IsCompleted { get; set; }

        // Display fields populated via SQL JOIN queries
        public string MemberName { get; set; }
        public string TrainerName { get; set; }
    }
}

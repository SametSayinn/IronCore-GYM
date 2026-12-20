namespace GymManagementSystem.Models
{
    // Membership entity; date-range and status validation are enforced in the Forms layer before persistence.
    public class Membership
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public int PlanId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }

        // Display fields populated via SQL JOIN queries
        public string MemberName { get; set; }
        public string PlanName { get; set; }
        public decimal PlanPrice { get; set; }
    }
}

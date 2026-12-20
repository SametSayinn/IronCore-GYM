namespace GymManagementSystem.Models
{
    public class MembershipPlan
    {
        public int Id { get; set; }
        public string PlanName { get; set; }
        public int DurationDays { get; set; }
        public decimal Price { get; set; }

        // Formatted label used by UI selectors; numeric price/duration validation happens prior to save.
        public string DisplayText => $"{PlanName} ({DurationDays} days - ${Price:F2})";

        public override string ToString() //Overriding the ToString method to provide a more meaningful representation of the MembershipPlan object when it is converted to a string. This is useful for displaying the plan details in UI elements like ComboBoxes or ListBoxes
        {
            return DisplayText;
        }
    }
}

using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Plan
{
    public class EditPlanViewModel
    {
        public string Name { get; set; }
        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days")]
        public int DurationDays { get; set; }
        [Required(ErrorMessage = "Description is required.")] // Client side validation
        public string Description { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Membership
{
    public class CreateMembershipViewModel
    {
        [Required(ErrorMessage = "Please Choose Member")]
        [Display(Name = "Member")]
        public int MemberId { get; set; }

        [Required(ErrorMessage = "Please Choose Plan")]
        [Display(Name = "Plan")]
        public int PlanId { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Start Date")]
        public DateTime? StartDate { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystem.ViewModel
{
    public class EditPlanViewModel
    {
        [Display(Name = "Plan Name")]
        public string PlanName { get; set; }
        [Required(ErrorMessage = "Description is Required")]
        [StringLength(200 , MinimumLength =5 , ErrorMessage = "Description Must Be Between 5 and 200 Characters")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Duration is Required")]
        [Range(1 , 365 ,ErrorMessage = "Duration Must Be Between 1 and 365")]
        [Display(Name = "Duration (Days)")]
            public int DurationDays { get; set; }
        [Required(ErrorMessage = "Price is Required")]
        [Range(0.1, 10000, ErrorMessage = "Price Must Be Between 0.1 and 10000")]
        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }

    }
}

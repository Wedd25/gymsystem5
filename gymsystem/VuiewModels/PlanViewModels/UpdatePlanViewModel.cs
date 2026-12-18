using gymsystem.Entities;
using System.ComponentModel.DataAnnotations;

namespace gymsystem.VuiewModels.PlanViewModels
{
    public class UpdatePlanViewModel
    {
        [Display(Name="Plan Name")]
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Description Is Required")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Description Must Be between 5 and 200")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "Duration Days Is Required")]
        [Range(1, 365, ErrorMessage = "DurationDays Must Be Between 1 and 365")]
        [Display(Name = "Duration Days")]

        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Price Is Required")]
        [Range(0.1, 10000, ErrorMessage = "Price Must Be Greater Than 0")]
        [Display(Name = "Price (EGP)")]

        public decimal Price { get; set; }

        #region RelationShip
        public ICollection<MemberShip> PlanSubscription { get; set; } = new HashSet<MemberShip>();
        #endregion
    }
}

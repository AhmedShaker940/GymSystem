using Microsoft.AspNetCore.Antiforgery;
using System.ComponentModel.DataAnnotations;

namespace MVC02.ViewModels.Plan
{
    public class EditPlanViewModel
    {
        public string  Name { get; set; }
        [Required(ErrorMessage ="Description Is Required")] // Client Side Validation
        public string Description { get; set; }
        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }
        [Range(1,365,ErrorMessage ="DurationDays Must Be Between 1 and 365")]
        [Required(ErrorMessage ="Duration Days is Required")]
        public int DurationDays { get; set; }
    }
}

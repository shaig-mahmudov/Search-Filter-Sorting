using System.ComponentModel.DataAnnotations;

namespace WebAppPractiece.Areas.Admin.ViewModels.CategoryVMs
{
    public class CreateCategoryVM
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
    }
}

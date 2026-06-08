using System.ComponentModel.DataAnnotations;

namespace SteakHouse.Areas.Admin.ViewModels.Category
{
    public record UpdateCategoryVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [StringLength(30, ErrorMessage = "Name can not exceed 30 symbols.")]
        [MinLength(2, ErrorMessage = "Name must be at least 2 symbols.")]
        public string Name { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace SteakHouse.Areas.Admin.ViewModels.Food
{
    public record UpdateFoodVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(30, ErrorMessage = "Name can not exceed 30 symbols.")]
        [MinLength(2, ErrorMessage = "Name must be at least 2 symbols.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Description is required")]
        [StringLength(30, ErrorMessage = "Description can not exceed 30 symbols.")]
        [MinLength(2, ErrorMessage = "Description must be at least 2 symbols.")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Price is required")]
        public decimal? Price { get; set; }
        [Required(ErrorMessage = "Category is required")]
        public int? CategoryId { get; set; }
        public string? ImageUrl { get; set; }
        public IFormFile ImageFile { get; set; }
    }
}

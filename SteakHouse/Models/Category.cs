using SteakHouse.Models.Base;

namespace SteakHouse.Models
{
    public class Category :BaseEntity
    {
        public string Name { get; set; }
        public List<Food> Foods { get; set; }
    }
}

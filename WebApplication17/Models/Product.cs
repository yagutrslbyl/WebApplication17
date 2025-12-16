using WebApplication17.Models.Base;

namespace WebApplication17.Models
{
    public class Product : BaseEntity
    {
       
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
    }

}

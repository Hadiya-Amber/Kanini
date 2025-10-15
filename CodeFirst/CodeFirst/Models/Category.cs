using System.ComponentModel.DataAnnotations;

namespace CodeFirst.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }

        //set navigation property
        public IList<Product> Product { get; set; }
    }
}

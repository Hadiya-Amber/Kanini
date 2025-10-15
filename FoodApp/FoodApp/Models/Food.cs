using System.ComponentModel.DataAnnotations;

namespace FoodApp.Models
{
    public class Food
    {
        [Key]
        public int FoodId { get; set; }
        public string Name { get; set; }
        public int price { get; set; }
        public string category { get; set; }
        public string imageurl { get; set; }
    }

}

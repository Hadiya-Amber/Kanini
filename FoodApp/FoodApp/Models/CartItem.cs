using System.ComponentModel.DataAnnotations;

namespace FoodApp.Models
{
    public class CartItem
    {
        [Key]
        public int Id { get; set; }
        public int FoodId { get; set; }
        public int Quantity { get; set; } = 1;

        public Food? Food { get; set; }
    }

}

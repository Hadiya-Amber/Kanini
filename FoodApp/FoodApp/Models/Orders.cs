namespace FoodApp.Models
{
    public class Orders
    {
        public int Id { get; set; }
        public ICollection<CartItem>? Items { get; set; }

    }
}

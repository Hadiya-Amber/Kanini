using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeFirst.Models
{
    public class Product
    {
        [Key]   //Annotations to make proId as primary key
        public int proId {  get; set; }
        public string proName { get; set; }
        public decimal price { get; set; }
        
        public int catId{ get; set; }

        //set navigation property
        [ForeignKey("catId")]
        public Category Category { get; set; }
    }
}

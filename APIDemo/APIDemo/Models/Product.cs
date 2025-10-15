using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace APIDemo.Models;

public partial class Product
{
    public int ProId { get; set; }

    public string ProName { get; set; } = null!;

    public decimal Price { get; set; }

    public int? CatId { get; set; }
    [ForeignKey("CatId")]

    public virtual Category? Cat { get; set; } = null!;
}

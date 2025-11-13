using System;
using System.Collections.Generic;

namespace GroceryGenie.Models;

public partial class ShoppingList
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public int? ProductId { get; set; }

    public int? Amount { get; set; }

    public double? TotalPrice { get; set; }

    public double? EstimatedCalories { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int Adet { get; set; }

    public virtual Product? Product { get; set; }

    public virtual User? User { get; set; }
}

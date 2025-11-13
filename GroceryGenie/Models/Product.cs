using System;
using System.Collections.Generic;

namespace GroceryGenie.Models;

public partial class Product
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public double? Calories { get; set; }

    public double? Fat { get; set; }

    public double? Protein { get; set; }

    public string? Barcode { get; set; }

    public int UserId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public double? Price { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public string? Category { get; set; }

    public int? Amount { get; set; }

    public string? Unit { get; set; }

    public virtual ICollection<ShoppingList> ShoppingLists { get; set; } = new List<ShoppingList>();
}

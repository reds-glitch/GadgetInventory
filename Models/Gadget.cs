using System.ComponentModel.DataAnnotations;

namespace GadgetInventory.Models;

public class Gadget
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(50)]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Category is required.")]
    public string Category { get; set; } = "";

    [Required(ErrorMessage = "Price is required.")]
    [Range(1, 1000000, ErrorMessage = "Price must be between 1 and 1,000,000.")]
    public decimal? Price { get; set; }

    [Required(ErrorMessage = "Quantity is required.")]
    [Range(0, 1000, ErrorMessage = "Quantity must be between 0 and 1,000.")]
    public int? Quantity { get; set; }
}
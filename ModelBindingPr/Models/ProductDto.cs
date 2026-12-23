using System.ComponentModel.DataAnnotations;

namespace ModelBindingPr.Models;

/// <summary>Product data sent by the client</summary>
public class ProductDto
{
    /// <summary>Product name</summary>
    [Required]
    public string Name { get; set; } = string.Empty;

    /// <summary>Product price</summary>
    public decimal Price { get; set; }
}

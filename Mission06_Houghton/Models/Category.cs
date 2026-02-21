namespace Mission06_Houghton.Models;
using System.ComponentModel.DataAnnotations;

public class Category
{
    [Key]
    public int CategoryId { get; set; }

    public string? CategoryName { get; set; }
}
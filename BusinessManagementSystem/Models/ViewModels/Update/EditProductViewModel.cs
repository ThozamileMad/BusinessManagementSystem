using BusinessManagementSystem.Models.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessManagementSystem.Models.ViewModels.Edit
{
    public class EditProductViewModel
    {
        [Required(ErrorMessage = "Product ID is required")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public int CategoryId { get; set; }
        public IEnumerable<SelectListItem> Categories { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        [StringLength(150, ErrorMessage = "Product name cannot exceed 150 characters.")]
        public string ProductName { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "SKU is required")]
        [StringLength(100, ErrorMessage = "SKU cannot exceed 100 characters.")]
        public string SKU { get; set; };

        [Required(ErrorMessage = "Purchase price is required")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal PurchasePrice { get; set; }

        [Required(ErrorMessage = "Selling price is required")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal SellingPrice { get; set; }

        [Required(ErrorMessage = "Quantity in stock is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity in stock must be a positive integer")]
        public int QuantityInStock { get; set; }

    }
}

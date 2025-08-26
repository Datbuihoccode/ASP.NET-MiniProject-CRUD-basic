using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DemoMVC.Models
{
    [Table("Products")]
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Giá trị phải lớn hơn 0")]
        public decimal Price { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Giá trị phải lớn hơn 0")]
        public int Quantity { get; set; }
    }
}

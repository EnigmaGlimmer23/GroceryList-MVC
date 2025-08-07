using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVCgrocerylist.Models
{
    public enum GroceryStatus
    {
        Pending = 0,
        Purchased = 1,
        Cancelled = 2,
        Expired = 3
    }
    public class grocery
    {
        public int Id { get; set; }

        [StringLength(60, MinimumLength = 3)]
        [Required]
        [Display(Name = "Item Name")]
        public string? Name { get; set; }

        [Display(Name = "Date of Purchase"), DataType(DataType.Date)]
        public DateTime buyingDate { get; set; }
        [Display(Name = "Notes")]

        [RegularExpression(@"^[A-Z]+[a-zA-Z0-9,.\s]*$"), Required, StringLength(30)]
        public string? Note { get; set; }

        [Range(1, 1000), DataType(DataType.Currency),Column(TypeName = "decimal(18, 2)")]
        public decimal? Price { get; set; }

        [Display(Name = "Status")]
        public GroceryStatus Status { get; set; } = GroceryStatus.Pending;
    }
}

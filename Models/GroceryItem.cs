using System.ComponentModel.DataAnnotations;

namespace GroceryTrackerAPI.Models
{
    public class GroceryItem
    {
        [Key]
        public int ItemId { get; set; }

        public int UserId { get; set; }

        public string ItemName { get; set; }
        public int Quantity { get; set; }
        public string Unit { get; set; }

        public DateTime Date { get; set; }
    }
}
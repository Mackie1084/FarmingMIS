using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FarminMIS.Models
{
    public class Item
    {
        [Key]
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }
        public string Unit { get; set; }
        public double  ReOrderLevel { get; set; }

        public int FarmId { get; set; }

        [ForeignKey("FarmId")]
        public Farm Farm { get; set; }
    }
}

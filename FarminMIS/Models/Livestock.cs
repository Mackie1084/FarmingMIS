using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FarminMIS.Models
{
    public class Livestock
    {
        [Key]
        public int LivestockId { get; set; }
        public string Type { get; set; }
        public string Breed { get; set; }
        public int Quantity { get; set; }
        public string HealthStatus { get; set; }
        public DateOnly LastVetCheck { get; set; }

        public int FarmId { get; set; }

        [ForeignKey("FarmId")]
        public Farm Farm { get; set; }
    }
}

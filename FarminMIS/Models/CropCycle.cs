using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FarminMIS.Models
{
    public class CropCycle
    {
        [Key]
        public int CycleId { get; set; }
        public DateOnly PlantingDate { get; set; }
        public DateOnly ExpectedHarvestDate { get; set; }
        public DateOnly ActualHarvestDate { get; set; }
        public double YieldKg { get; set; }
        public string Remarks { get; set; }
        public int FarmFieldId { get; set; }

        [ForeignKey("FarmFieldId")]
        public FarmField FarmField { get; set; }

        public int CropId { get; set; }

        [ForeignKey("CropId")]
        public Crop Crop { get; set; }

        public ICollection<Task> Task { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace FarminMIS.Models
{
    public class Crop
    {
        [Key]
        public int CropId { get; set; }
        public string CropName { get; set; }
        public string CropType { get; set; }
        public int GrowthDurationDays { get; set; }
        public string Season { get; set; }

        public ICollection<CropCycle> CropCycle { get; set; }
    }
}

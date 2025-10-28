using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FarminMIS.Models
{
    public class FarmField
    {
        [Key]
        public int FarmFieldId { get; set; }
        public string FarmFieldName { get; set; }
        public double AreaHectares { get; set; }
        public string SoilType { get; set; }
        public string IrrigationType { get; set; }
        public string Status { get; set; }

        public int FarmId { get; set; }

        [ForeignKey("FarmId")]
        public Farm Farm { get; set; }

        public ICollection<CropCycle> CropCycle { get; set; }
    }
}

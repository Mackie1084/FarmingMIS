using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FarminMIS.Models
{
    public class Weather
    {
        [Key]
        public int WeatherId { get; set; }
        public DateOnly RecordDate { get; set; }
        public double TemperatureC{ get; set; }
        public double RainfallMM { get; set; }
        public double HumidityPercent { get; set; }
        public string Notes { get; set; }
        public int FarmId { get; set; }

        [ForeignKey("FarmId")]
        public Farm Farm { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace FarminMIS.Models
{
    public class Equipment
    {
        [Key]
        public int EquipmentId { get; set; }
        public string EquipmentName { get; set; }
        public string Type { get; set; }
        public DateOnly PurchaseDate { get; set; }
        public string ConditionStatus { get; set; }
        public DateOnly LastMaintenanceDate { get; set; }
        public DateOnly NextMaintenanceDate { get; set; }

        public int FarmId { get; set; }

        public Farm Farm { get; set; }
    }
}

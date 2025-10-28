using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FarminMIS.Models
{

    public class Task
    {
        [Key]
        public int TaskId { get; set; }
        public string TaskName { get; set; }

        public string Description { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string Status { get; set; }
        public int EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public Employee Employee { get; set; }

        public int CycleId { get; set; }

        [ForeignKey("CycleId")]
        public CropCycle CropCycle { get; set; }


    }
}

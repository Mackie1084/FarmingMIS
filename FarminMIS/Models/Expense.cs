using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Principal;

namespace FarminMIS.Models
{
    public class Expense
    {
        [Key]
        public int ExpenseId { get; set; }

        public DateOnly ExpenseDate { get; set; }
        public string Category { get; set; }
        public double  Amount { get; set; }
        public string Remarks { get; set; }

        public int FarmId { get; set; }

        [ForeignKey("FarmId")]
        public Farm Farm { get; set; }
    }
}

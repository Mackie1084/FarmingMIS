using System.ComponentModel.DataAnnotations;

namespace FarminMIS.Models
{
    public class Farm
    {
        [Key]
        public int FarmId { get; set; }
        public string FarmName { get; set; }
        public string Location { get; set; }
        public double FarmSize { get; set; }
        public string OwnerName { get; set; }
        public string ContactNo { get; set; }

        public ICollection<FarmField> FarmField { get; set; }
        public ICollection<Equipment> Equipment { get; set; }

        public ICollection<Employee> Employee { get; set; }
        public ICollection<Livestock> Livestocks { get; set; }
        public ICollection<Item> Item { get; set; }

        public ICollection<Expense> Expense { get; set; }

        public ICollection<Weather> Weather { get; set; }
    }
}

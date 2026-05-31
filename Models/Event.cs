using System.ComponentModel.DataAnnotations;

namespace SmartEventMVC.Models
{
    public class Event
    {
        [Key]
        public int EventId { get; set; }

        [Required]
        [StringLength(100)]
        public string EventName { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Location { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required]
        [Range(1, 100000)]
        public int Seat { get; set; }

        [Required]
        [Range(1, 100000)]
        public decimal Price { get; set; }
    }
}
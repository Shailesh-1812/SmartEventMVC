using System.ComponentModel.DataAnnotations;

namespace SmartEventMVC.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }

        public int EventId { get; set; }

        public int UserId { get; set; }

        public string? EventName { get; set; }
        [Range(1, 10)]
        public int Seats { get; set; }

        public decimal TotalAmount { get; set; }
    }
}
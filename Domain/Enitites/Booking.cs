using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enitites
{
    public class Booking
    {
        public int Id { get; set; }

        // Foreign keys
        public int RoomId { get; set; }
        public int? UserId { get; set; }

        // Date range
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }

        // Status
        public string Status { get; set; } = "Confirmed";

        // Price
        public decimal TotalPrice { get; set; }

        // Metadata
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Room Room { get; set; }
        public User? User { get; set; } 
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Models
{
    public class Room
    {
        public int RoomId { get; set; }

        [Required]
        public string RoomType { get; set; } = string.Empty;

        public int Capacity { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PricePerNight { get; set; }

        public string? Description { get; set; }

        // свободен / занят
        [Required]
        public string Status { get; set; } = "Свободен";

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}

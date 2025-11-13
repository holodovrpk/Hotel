using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Models
{
    public class Booking
    {
        public int BookingId { get; set; }

        // FK Room
        public int RoomId { get; set; }
        [ForeignKey("RoomId")]
        public Room Room { get; set; }

        // FK Client
        public int ClientId { get; set; }
        [ForeignKey("ClientId")]
        public Client Client { get; set; }

        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }

        // подтверждено / отменено
        public string Status { get; set; } = "Подтверждено";

        [Column(TypeName = "decimal(12,2)")]
        public decimal TotalCost { get; set; }

        public DateTime BookingDate { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.OperationalM
{
    public class AvailableRoomDto
    {
        public int Id { get; set; }

        public string RoomName { get; set; } = string.Empty;

        public int Capacity { get; set; }

        public decimal PricePerNight { get; set; }

        public decimal TotalPrice { get; set; }
    }
}

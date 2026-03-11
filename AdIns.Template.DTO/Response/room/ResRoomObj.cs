using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.room
{
    public class ResRoomObj
    {
        public long RoomId { get; set; }
        public string RoomNumber { get; set; }
        public string RoomStat { get; set; }
        public long RoomTypeId { get; set; }
        public string RoomTypeName { get; set; } // Tambahan untuk display di Paging
        public decimal PricePerNight { get; set; }
        public int MaxCapacity { get; set; }
        public long? ConnectedRoomId { get; set; }
        public string ConnectedRoomNumber { get; set; } // Tambahan untuk display
    }
}

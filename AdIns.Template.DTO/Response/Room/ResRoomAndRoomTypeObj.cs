using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Room
{
    public class ResRoomAndRoomTypeObj
    {
        public long RoomId { get; set; }
        public string RoomNumber { get; set; }
        public long RoomTypeId { get; set; }
        public decimal PricePerNight { get; set; }
        public string RoomStat { get; set; }
        public int MaxCapacity { get; set; }
        public long? ConnectedRoomId { get; set; }
        public string RoomTypeName { get; set; }
        public char IsActive { get; set; }
    }
}

using AdIns.Template.DTO.Response.RoomType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Room
{
    public class ResRoomWithTypeObj
    {
        public long RoomId { get; set; }
        public string RoomNumber { get; set; }
        public string RoomStat { get; set; }
        public decimal PricePerNight { get; set; }
        public int MaxCapacity { get; set; }
        public long? ConnectedRoomId { get; set; }
        public ResRoomTypeObj RoomType { get; set; }
        public ResConnectedRoomObj ConnectedRoom { get; set; }
    }
}

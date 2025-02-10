using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.CustomObj
{
    public class RoomObj
    {
        public string RoomNo { get; set; }
        public long RoomTypeId { get; set; }
        public decimal PricePerNight { get; set; }
        public string RoomStat { get; set; }
        public int MaxCapacity { get; set; }
        public long? ConnectedRoomId { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Product
{
    public class ReqEditRoomObj
    {
        public string RoomNumber { get; set; }
        public string RoomStat { get; set; }
        public long RoomTypeID { get; set; }
        public decimal PricePerNight { get; set; }
        public int MaxCapacity { get; set; }
        public long? ConnectedRoomId { get; set; }
    }
}

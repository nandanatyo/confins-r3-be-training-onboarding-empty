using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Room
{
    public class ResRoomViewObj : BaseResponseObj
    {
        public long RoomId { get; set; }

        public string RoomNumber { get; set; }

        public decimal PricePerNight { get; set; }

        public int MaxCapacity { get; set; }

        public string RoomTypeName { get; set; }

        public string ConnectedRoomNumber { get; set; }
    }
}

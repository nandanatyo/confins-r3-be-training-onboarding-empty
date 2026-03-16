using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Room
{
    public class ResRoomObj : BaseResponseObj
    {
        public long RoomId { get; set; }
        public string RoomNumber { get; set; }
        public string RoomStat { get; set; }
        public long RoomTypeId { get; set; }
        public decimal PricePerNight { get; set; }
        public int MaxCapacity { get; set; }
        public string RoomTypeAndNumber { get; set; }
        public long? ConnectedRoomId { get; set; }
    }
}

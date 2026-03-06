using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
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
        public string RoomTypeName { get; set; }
        public decimal PricePerNight { get; set; }
        public int MaxCapacity { get; set; }

        [AllowNull]
        public long? ConnectedRoomId { get; set; }

        [AllowNull]
        public string? ConnectedRoomNumber { get; set; }
    }
}

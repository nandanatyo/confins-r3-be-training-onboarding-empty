using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;
using System.ComponentModel.DataAnnotations;

namespace AdIns.Template.DTO.Request.Room
{
    public class ReqAddRoomObj : BaseRequestObj
    {
        [Required]
        public string RoomNumber { get; set; }

        [Required]
        public string RoomStat { get; set; }

        [Required]
        public long RoomTypeId { get; set; }

        [Required]
        public decimal PricePerNight { get; set; }

        [Required]
        public int MaxCapacity { get; set; }

        public long? ConnectedRoomId { get; set; }
    }
}

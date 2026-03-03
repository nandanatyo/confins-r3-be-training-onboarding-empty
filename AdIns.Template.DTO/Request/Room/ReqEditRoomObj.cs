using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Room
{
    public class ReqEditRoomObj : BaseRequestObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Room Id Cannot Be Empty!")]
        public long RoomId { get; set; }
        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Room Number Cannot Be Empty!")]
        public string RoomNumber { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Room Stat Cannot Be Empty!")]
        public string RoomStat { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Room Type Id Cannot Be Empty!")]
        public long RoomTypeId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Price Cannot Be Empty!")]
        public decimal PricePerNight { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Max Capacity Cannot Be Empty!")]
        public int MaxCapacity { get; set; }
        public long? ConnectedRoomId { get; set; }
    }
}

using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Room
{
    public class ReqAddRoomObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Room number cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Room number cannot be empty")]
        public string RoomNumber { get; set; }
        public string RoomStat { get; set; }
        public decimal PricePerNight { get; set; }
        public int MaxCapacity { get; set; }


        public long RoomTypeId { get; set; }
        public long? ConnectedRoomId { get; set; }

        
    }
}

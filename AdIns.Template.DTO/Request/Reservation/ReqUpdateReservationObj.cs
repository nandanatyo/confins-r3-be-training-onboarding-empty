using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.RoomService;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Room
{
    public class ReqUpdateReservationObj : BaseRequestObj
    {
        [Required]
        public long ReservationId { get; set; }

        [Required]
        public long GuestId { get; set; }

        [Required]
        public long RoomId { get; set; }

        [Required]
        public DateTime CheckInDt { get; set; }

        [Required]
        public DateTime CheckOutDt { get; set; }

        public List<ReqAddRoomServiceObj> RoomServices { get; set; }
    }
}

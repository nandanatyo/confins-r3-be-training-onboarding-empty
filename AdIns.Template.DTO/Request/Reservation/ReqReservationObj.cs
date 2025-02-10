using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.CustomObj;
using AdIns.Template.DTO.Request.RoomService;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Reservation
{
    public class ReqReservationObj : BaseRequestObj
    {
        public string ReservationNo { get; set; }

        [Required(ErrorMessage = "Guest ID cannot be empty")]
        public long GuestId { get; set; }

        [Required(ErrorMessage = "Room ID cannot be empty")]
        public long RoomId { get; set; }

        [Required(ErrorMessage = "Check In Date cannot be empty")]
        public DateTime CheckInDt { get; set; }

        [Required(ErrorMessage = "Check Out Date cannot be empty")]
        public DateTime CheckOutDt { get; set; }

        public List<RoomServiceObj> ListRoomServices { get; set; }
    }
}

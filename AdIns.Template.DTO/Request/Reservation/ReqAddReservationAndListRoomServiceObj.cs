using System;
using System.ComponentModel.DataAnnotations;
using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.RoomService;

namespace AdIns.Template.DTO.Request.Reservation
{
	public class ReqAddReservationAndListRoomServiceObj: BaseRequestObj
	{
        [Required]
        public long GuestId { get; set; }

        [Required]
        public long RoomId { get; set; }

        [Required]
        public DateTime CheckInDt { get; set; }

        [Required]
        public DateTime CheckOutDt { get; set; }

        public ReqListRoomServiceObj ListRoomServiceObj { get; set; }
    }
}
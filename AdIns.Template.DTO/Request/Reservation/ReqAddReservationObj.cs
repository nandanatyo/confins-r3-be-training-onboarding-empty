using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.RoomService;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Reservation
{
    public class ReqAddReservationObj : BaseRequestObj
    {
        public string ReservationIdNo { get; set; }
        public long GuestId { get; set; }
        public long RoomId { get; set; }
        public string? RoomNo { get; set; }
        public DateTime CheckInDt { get; set; }
        public DateTime CheckOutDt { get; set; }
        public decimal TotalPrice { get; set; }
        public List<ReqRoomServiceObj> ListRoomServices { get; set; }
    }
}

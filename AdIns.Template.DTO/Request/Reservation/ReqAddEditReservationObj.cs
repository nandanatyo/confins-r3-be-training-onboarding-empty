using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.RoomService;

namespace AdIns.Template.DTO.Request.Reservation
{
    public class ReqAddEditReservationObj : BaseRequestObj
    {
        public string ReservationIdNo { get; set; }
        public long GuestId { get; set; }
        public long RoomId { get; set; }
        public DateTime CheckInDt { get; set; }
        public DateTime CheckOutDt { get; set; }
        public decimal TotalPrice { get; set; }
        public long ReservationId { get; set; }
        public List<ReqRoomServiceObj> Services { get; set; }
    }
}

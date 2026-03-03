using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.Service;
using System;
using System.Collections.Generic;

namespace AdIns.Template.DTO.Request.Reservation
{
    public class ReqAddEditReservationObj : BaseRequestObj
    {
        public long? ReservationId { get; set; }
        public long GuestId { get; set; }
        public long RoomId { get; set; }
        public DateTime CheckInDt { get; set; }
        public DateTime CheckOutDt { get; set; }
        public List<ReqRoomServiceObj> RoomServices { get; set; } = new List<ReqRoomServiceObj>();
    }

}

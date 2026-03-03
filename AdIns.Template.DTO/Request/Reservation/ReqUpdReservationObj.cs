using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.RoomService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Reservation
{
    public class ReqUpdReservationObj : BaseRequestObj
    {
        public string ReservationIdNo { get; set; }
        public string GuestIdNo { get; set; }
        public string RoomNumber { get; set; }
        public DateTime CheckInDt { get; set; }
        public DateTime CheckOutDt { get; set; }
        public List<ReqAddRoomServiceObj> AddRoomServices { get; set; }
    }
}

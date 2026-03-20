using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Reservation
{
    public class ResListRoomServiceObj : BaseResponseObj
    {
        public long GuestId { get; set; }
        public string GuestName { get; set; }
        public string RoomNumber { get; set; }
        public long RoomId { get; set; }
        //public string ServiceDescr { get; set; }
        //public decimal ServicePrice { get; set; }
        //public DateTime ServiceDt { get; set; }
        //public long ReservationId { get; set; }
        public string ReservationIdNo { get; set; }
        public bool IsVip { get; set; }
        public decimal RoomServicePrice { get; set; }
        public decimal RoomPrice { get; set; }
        public DateTime CheckInDt { get; set; }
        public DateTime? CheckOutDt { get; set; }
        public decimal TotalPrice { get; set; }
        public List<RoomServiceObj> ListRoomServiceObj { get; set; }
    }
}

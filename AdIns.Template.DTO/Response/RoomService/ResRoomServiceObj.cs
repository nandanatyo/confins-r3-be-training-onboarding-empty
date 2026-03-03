using AdIns.DataModel.Base;
using System;

namespace AdIns.Template.DTO.Response.RoomService
{
    public class ResRoomServiceObj : BaseResponseObj
    {
        public long ServiceId { get; set; }
        public long ReservationId { get; set; }
        public string ServiceDescr { get; set; }
        public decimal ServicePrice { get; set; }
        public DateTime ServiceDt { get; set; }
    }
}

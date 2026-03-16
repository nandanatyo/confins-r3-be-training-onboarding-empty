using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.RoomService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Reservation
{
    public class ResReservationObj : BaseResponseObj
    {
        public long ReservationId { get; set; }
        public string ReservationIdNo { get; set; }
        public string FullName { get; set; }
        public string IdNo { get; set; }
        public string RoomNumber { get; set; }
        public long RoomId { get; set; }
        public DateTime CheckInDt { get; set; }
        public DateTime CheckOutDt { get; set; }

        public List<ResAllRoomServicesObj> ListRoomServices { get; set; }
    }
}

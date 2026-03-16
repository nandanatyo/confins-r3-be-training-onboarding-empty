using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.RoomService
{
    public class ResAllRoomServicesObj
    {
        public long ServiceId { get; set; }
        public long ReservationId { get; set; }
        public string ServiceDesc { get; set; }
        public decimal ServicePrice { get; set; }
        public DateTime ServiceDt { get; set; }
    }
}

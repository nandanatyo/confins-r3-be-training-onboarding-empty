using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.CustomObj
{
    public class RoomServiceObj
    {
        public long ReservationId { get; set; }
        public string ServiceDescr { get; set; }
        public DateTime ServiceDt { get; set; }
        public decimal ServicePrice { get; set; }
    }
}

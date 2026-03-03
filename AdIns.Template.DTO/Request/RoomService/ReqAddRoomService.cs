using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.RoomService
{
    public class ReqAddRoomService : BaseRequestObj
    {
        public long ReservationId { get; set; }
        public string ServiceDescr { get; set; }
        public decimal ServicePrice { get; set; }
        public DateTime ServiceDt { get; set; }
    }
}

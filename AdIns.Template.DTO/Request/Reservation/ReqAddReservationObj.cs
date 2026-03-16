using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Reservation
{
    public class ReqAddReservationObj : BaseRequestObj
    {

        [Required]
        public long GuestId { get; set; }

        [Required]
        public long RoomId { get; set; }

        [Required]
        public DateTime CheckInDt { get; set; }

        [Required]
        public DateTime CheckOutDt { get; set; }

        //[Required]
        //public decimal TotalPrice { get; set; }

        public List<ReqRoomServiceObj> Services { get; set; }
    }
}

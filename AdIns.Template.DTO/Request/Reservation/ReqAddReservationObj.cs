using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Reservation
{
    public class ReqAddReservationObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage= "IdNo Cant Be Empty")]
        [AllowNull]
        public long ReservationId { get; set; }
        public string ReservationIdNo { get; set; }
        //public bool IsFinished { get; set; }
        public string RoomNo { get; set; }
        public string CheckInDt { get; set; }

    }
}

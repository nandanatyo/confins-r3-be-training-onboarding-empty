using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Reservation
{
    public class ReqAddReservationObj: BaseRequestObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "IdNo cannot be empty")]
        [AllowNull]
        public long ReservationIdNo { get; set; }
        public string CheckInDt { get; set; }
        public string RoomNumber { get; set; }

    }
}

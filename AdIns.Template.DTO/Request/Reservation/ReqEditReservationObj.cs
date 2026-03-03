using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Reservation
{
    public class ReqEditReservationObj : ReqAddReservationObj
    {
        [Required]
        public long ReservationId { get; set; }
    }
}

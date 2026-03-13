using System.ComponentModel.DataAnnotations;

namespace AdIns.Template.DTO.Request.Reservation
{
    public class ReqDeleteReservationObj
    {
        [Required]
        public long ReservationId { get; set; }
    }
}
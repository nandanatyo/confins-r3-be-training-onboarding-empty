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
    public class ReqEditeservationObj : BaseRequestObj
    {
        public long ReservationId { get; set; }

        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Reservation No cannot be empty")]
        [StringLength(13, ErrorMessage = "Reservation No cannot be more than 100 words")]
        public string ReservationIdNo { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Guest ID cannot be empty")]
        public long GuestId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Room ID cannot be empty")]
        public long RoomId { get; set; }

        [DataType(DataType.DateTime)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Check In date cannot be empty")]
        public DateTime CheckInDt { get; set; }

        [DataType(DataType.DateTime)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Check Out date cannot be empty")]
        public DateTime CheckOutDt { get; set; }

        public decimal TotalPrice { get; set; }
    }
}

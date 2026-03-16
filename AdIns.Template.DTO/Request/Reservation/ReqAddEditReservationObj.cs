using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.Reservation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AdIns.Template.DTO.Request.Reservation
{
    public class ReqAddEditReservationObj : BaseRequestObj
    {
        public long? ReservationId { get; set; } 

        [DataType(DataType.Text)]
        [StringLength(13, ErrorMessage = "Reservation Id No cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Reservation Id No cannot be empty")]
        public string ReservationIdNo { get; set; }

        [Required(ErrorMessage = "Guest cannot be empty")]
        public long GuestId { get; set; }

        [Required(ErrorMessage = "Room cannot be empty")]
        public long RoomId { get; set; }

        [Required(ErrorMessage = "Check In Date cannot be empty")]
        public DateTime CheckInDt { get; set; }

        [Required(ErrorMessage = "Check Out Date cannot be empty")]
        public DateTime CheckOutDt { get; set; }

        [Required(ErrorMessage = "Total Price cannot be empty")]
        public decimal TotalPrice { get; set; }

        public List<ReqRoomServiceObj> Services { get; set; }
    }
}
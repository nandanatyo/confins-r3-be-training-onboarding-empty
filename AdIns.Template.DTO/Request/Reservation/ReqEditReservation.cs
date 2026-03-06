using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request
{
    public class ReqEditReservationObj : BaseRequestObj
    {
        [Required(ErrorMessage = "Reservation Id cannot be empty")]
        public long ReservationId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Full Name cannot be more than {1}")]
        [Required(AllowEmptyStrings = true)]
        public string GuestIdNo { get; set; }

        [Required(ErrorMessage = "RoomId cannot be empty")]
        [Range(1, long.MaxValue, ErrorMessage = "Room Id must be greater than 0")]
        public long RoomId { get; set; }

        [Required(ErrorMessage = "Check In Date cannot be empty")]
        [DataType(DataType.DateTime)]
        public DateTime CheckInDt { get; set; }

        [DataType(DataType.DateTime)]
        [AllowNull]
        public DateTime? CheckOutDt { get; set; }

        [Required(ErrorMessage = "Room Services cannot be empty")]
        public List<ReqAddRoomServiceObj> RoomServices { get; set; }
    }
}

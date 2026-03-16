using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.RoomService;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Reservation
{
    public class ReqAddReservationAndRSObj : BaseRequestObj 
    {
        //[DataType(DataType.Text)]
        //[StringLength(13, ErrorMessage = "Reservation Id No cannot be more than {1}")]
        //[Required(AllowEmptyStrings = false, ErrorMessage = "Reservation Id No cannot be empty")]
        public string ReservationIdNo { get; set; }
        public long ReservationId { get; set; }
        public long GuestId { get; set; }
        public string GuestName { get; set; }
        public bool IsVip { get; set; }
        public long RoomId { get; set; }
        public string RoomNumber { get; set; }
        public decimal RoomServicePrice { get; set; }
        public decimal RoomPrice { get; set; }
        public DateTime CheckInDt { get; set; }
        public DateTime? CheckOutDt { get; set; }
        public decimal TotalPrice { get; set; }
        public List<ReqAddRoomService> ListAddRoomServiceObj { get; set; }
    }
}

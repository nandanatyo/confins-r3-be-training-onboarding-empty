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
    public class ReqAddReservationAndRoomServiceObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Id No cannot be more than {1} characters")]
        //[Required(AllowEmptyStrings = false, ErrorMessage = "Id No cannot be empty")]
        public string ReservationIdNo { get; set; }
        public string IdNo { get; set; }
        public string RoomNumber { get; set; }
        public long RoomId { get; set; }
        public DateTime CheckInDt { get; set; }
        public DateTime CheckOutDt { get; set; }
        public decimal TotalPrice { get; set; }

        public List<ReqAddRoomServiceObj> RoomServices { get; set; }
    }
}

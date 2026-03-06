using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Room
{
    public class ReqAddEditRoomObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Room Number cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Room Number cannot be empty")]
        public string RoomNumber { get; set; }


        [Required(ErrorMessage = "Price cannot be empty")]
        public decimal PricePerNight { get; set; }


        [Required(ErrorMessage = "Max Capacity cannot be empty")]
        public int MaxCapacity { get; set; }


        [Required(ErrorMessage = "Room Type must be picked!")]
        public long RoomType { get; set; }


        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Room Status cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Room Status cannot be empty")]
        public string RoomStat { get; set; }


        [Required(ErrorMessage = "Connected room must be picked!")]
        public long ConnectedRoom { get; set; }
    }
}

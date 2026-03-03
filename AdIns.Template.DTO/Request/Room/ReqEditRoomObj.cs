using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Room
{
    public class ReqEditRoomObj : BaseRequestObj
    {
        public long RoomId { get; set; }

        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Room number cannot be empty")]
        [StringLength(100, ErrorMessage = "Room number cannot be more than 100 words")]
        public string RoomNumber { get; set; }

        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Room status cannot be empty")]
        [StringLength(100, ErrorMessage = "Room status cannot be more than 100 words")]
        public string RoomStat { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Room type cannot be empty")]
        public long RoomTypeId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Price per night cannot be empty")]
        public decimal PricePerNight { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Room max capacity cannot be empty")]
        public int MaxCapacity { get; set; }

        [AllowNull]
        public long? ConnectedRoomId { get; set; }
    }
}

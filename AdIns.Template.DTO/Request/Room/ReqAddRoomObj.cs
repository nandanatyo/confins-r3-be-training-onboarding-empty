using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics.CodeAnalysis;

namespace AdIns.Template.DTO.Request.Room
{
    public class ReqAddRoomObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Room Number cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Room Number cannot be empty")]
        public string RoomNumber { get; set; }

        [Required(ErrorMessage = "Room Type ID cannot be empty")]
        public long RoomTypeId { get; set; }

        [Required(ErrorMessage = "Price per Night cannot be empty")]
        public decimal PricePerNight { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Room Status cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Room Status cannot be empty")]
        public string RoomStat { get; set; }

        [Required(ErrorMessage = "Max Capacity cannot be empty")]
        public int MaxCapacity { get; set; }

        [AllowNull]
        public long ConnectedRoomId { get; set; }
    }
}

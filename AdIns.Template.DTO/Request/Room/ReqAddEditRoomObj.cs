using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.Room
{
    public class ReqAddEditRoomObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Room number cannot be longer than 100 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Room number cannot be empty")]
        public string RoomNumber { get; set; }
        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Room stat cannot be longer than 100 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Room stat cannot be empty")]
        public string RoomStat { get; set; }
        public long RoomTypeId { get; set; }
        public decimal PricePerNight { get; set; }
        public int MaxCapacity { get; set; }

        [AllowNull]
        public long? ConnectedRoomId { get; set; }
    }
}

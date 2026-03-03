using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Room
{
    public class ReqAddRoomObj : BaseRequestObj
    {
        [Required]
        [StringLength(100)]
        public string RoomNumber { get; set; }

        [Required]
        [RegularExpression("^(AV|NA)$", ErrorMessage = "RoomStat must be AV or NA")]
        public string RoomStat { get; set; }

        [Required]
        public long RoomTypeId { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Price must be positive")]
        public decimal PricePerNight { get; set; }

        [Range(1, 4, ErrorMessage = "MaxCapacity cannot be more than 4")]
        public int MaxCapacity { get; set; }

        public long? ConnectedRoomId { get; set; }
    }
}

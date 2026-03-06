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
    public class ReqEditRoomObj : BaseRequestObj
    {
        [Required(ErrorMessage = "Room Id cannot be empty")]
        public long RoomId { get; set; }

        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = true)]
        [StringLength(100, ErrorMessage = "Room Number cannot be more than {1}")]

        public string RoomNumber { get; set; }

        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = true)]
        [StringLength(100, ErrorMessage = "Room Status cannot be more than {1}")]
        [RegularExpression("AV|NA", ErrorMessage = "Room Status must be AV or NA")]
        public string RoomStat { get; set; }

        [Required(ErrorMessage = "Room Type Id cannot be empty")]
        [Range(1, long.MaxValue, ErrorMessage = "Room Type Id must be greater than 0")]
        public long RoomTypeId { get; set; }

        [Required(ErrorMessage = "Price Per Night cannot be empty")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price Per Night must be greater than 0")]
        public decimal PricePerNight { get; set; }

        [Required(ErrorMessage = "Max Capacity cannot be empty")]
        [Range(1, 4, ErrorMessage = "Max Capacity must be greater than 0")]
        public int MaxCapacity { get; set; }

        [AllowNull]
        [Range(1, long.MaxValue, ErrorMessage = "Connected Room Id must be greater than 0")]
        public long? ConnectedRoomId { get; set; }
    }
}

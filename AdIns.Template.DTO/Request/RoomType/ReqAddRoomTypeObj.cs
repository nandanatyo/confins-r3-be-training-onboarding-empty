using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.RoomType
{
    public class ReqAddRoomTypeObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(13, ErrorMessage = "Room Type Code cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Room Type Code cannot be empty")]
        public string RoomTypeCode { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Room Type Name cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Room Type Name cannot be empty")]
        public string RoomTypeName { get; set; }
        public bool IsActive { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.RoomService
{
    public class ReqRoomServiceObj : BaseRequestObj
    {
        public long ServiceId { get; set; }
        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "Service description cannot be longer than 200 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Service description cannot be empty")]
        public string ServiceDescr { get; set; }
        public decimal ServicePrice { get; set; }
        public DateTime ServiceDt { get; set; }
    }
}

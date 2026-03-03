using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.roomservice
{
    public class ReqRoomServiceObj
    {
        public long ReservationId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "Service Description cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Service Description cannot be empty")]
        public string ServiceDescr { get; set; }

        public decimal ServicePrice { get; set; }
        public DateTime ServiceDt { get; set; }
    }
}

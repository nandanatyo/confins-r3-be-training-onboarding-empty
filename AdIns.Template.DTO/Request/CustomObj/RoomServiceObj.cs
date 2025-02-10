using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.CustomObj
{
    public class RoomServiceObj
    {


        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "Room Service Description cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Room Service Description cannot be empty")]
        public string ServiceDescr { get; set; }

        [Required(ErrorMessage = "Service Date cannot be empty")]
        public DateTime ServiceDt { get; set; }

        [Required(ErrorMessage = "Service Price cannot be empty")]
        public decimal ServicePrice { get; set; }
    }
}

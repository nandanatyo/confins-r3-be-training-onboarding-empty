using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Reservation
{
    public class ReqRoomServiceObj
    {
        [Required]
        public string ServiceDescr { get; set; }

        [Required]
        public decimal ServicePrice { get; set; }

        [Required]
        public DateTime ServiceDt { get; set; }
    }
}

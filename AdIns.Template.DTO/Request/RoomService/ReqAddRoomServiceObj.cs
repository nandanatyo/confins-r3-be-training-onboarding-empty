using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.RoomService
{
    public class ReqAddRoomServiceObj : BaseRequestObj
    {
        [Required]
        [StringLength(200)]
        public string ServiceDescr { get; set; }

        [Range(0, double.MaxValue)]
        public decimal ServicePrice { get; set; }

        [Required]
        public DateTime ServiceDt { get; set; }
    }
}

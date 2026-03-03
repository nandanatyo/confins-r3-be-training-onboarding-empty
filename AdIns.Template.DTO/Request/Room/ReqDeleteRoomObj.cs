using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;
using System.ComponentModel.DataAnnotations;

namespace AdIns.Template.DTO.Request.Room
{
    public class ReqDeleteRoomObj : BaseRequestObj
    {
        [Required]
        public long RoomId { get; set; }
    }
}

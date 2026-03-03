using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Room
{
    public class ReqEditRoomObj : ReqAddRoomObj
    {
        [Required]
        public long RoomId { get; set; }
    }
}

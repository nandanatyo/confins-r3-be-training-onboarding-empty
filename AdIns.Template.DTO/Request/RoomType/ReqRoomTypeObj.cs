using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.RoomType
{
    public class ReqRoomTypeObj : BaseRequestObj
    {
        public string RoomTypeName { get; set; }

        public char IsActive { get; set; }
    }
}

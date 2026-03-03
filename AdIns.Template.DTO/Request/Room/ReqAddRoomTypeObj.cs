using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Room
{
    public class ReqAddRoomTypeObj : BaseRequestObj
    {
        public string RoomTypeCode { get; set; }
        public string RoomTypeName { get; set; }
    }
}

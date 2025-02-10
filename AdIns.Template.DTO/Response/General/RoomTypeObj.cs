using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.CustomObj
{
    public class RoomTypeObj
    {
        public long RoomTypeId { get; set; }
        public string RoomTypeName { get; set; }
        public char IsActive { get; set; }
    }
}

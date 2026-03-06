using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response
{
    public class ResRoomDetailObj
    {
        public string RoomNumber { get; set; }
        public decimal Price { get; set; }
        public int MaxCapacity { get; set; }
        public string RoomType { get; set; }
        public string RoomStat { get; set; }
        public List<string> ConnectedNumbers { get; set; }
    }
}

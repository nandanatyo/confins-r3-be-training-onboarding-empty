using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Room
{
    public class ReqListAddRoomAndRoomTypeObj : BaseRequestObj
    {
        public List<ReqAddRoomAndRoomTypeObj> listAddRoomAndRoomTypeObj {  get; set; }
    }
}

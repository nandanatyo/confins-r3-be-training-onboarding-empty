using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.Room;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Guest
{
    public class ResGuestListObj : BaseResponseObj
    {
        public List<ResGuestObj> ListGuestObj { get; set; }
    }
}

using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Office
{
    public class ResMainOfficeObj: BaseResponseObj
    {
        public long OfficeId { get; set; }
        public string OfficeName { get; set; }
    }
}

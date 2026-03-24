using AdIns.DataModel.Base;
using AdIns.Foundation.DTO.Response.DMS.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.RefZipcode
{
    public class ResAllZipcodeObj : BaseResponseObj
    {
        public List<ResZipcodeObj> ZipcodeObjList { get; set; }
    }
}

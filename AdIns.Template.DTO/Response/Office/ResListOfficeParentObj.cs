using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Office
{
    public class ResListOfficeParentObj: BaseResponseObj
    {
        public List<ResOfficeParentObj> ResOfficeParentObjList { get; set; }
    }
}

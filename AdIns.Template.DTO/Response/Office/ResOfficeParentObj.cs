using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Office
{
    public class ResOfficeParentObj : BaseResponseObj
    {
        public long ParentOfficeId { get; set; }
        public string ParentOfficeName { get; set; }
    }
}

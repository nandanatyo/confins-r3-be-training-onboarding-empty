using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.Office
{
    public class ResListOfficeObj : BaseResponseObj
    {
        public List<ResOfficeObj> ListOffice { get; set; }
    }
}

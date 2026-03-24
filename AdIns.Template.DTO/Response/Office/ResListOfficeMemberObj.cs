using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Office
{
    public class ResListOfficeMemberObj : BaseResponseObj
    {
        public List<ResOfficeMemberObj> ListChildOffice { get; set; }
    }
}

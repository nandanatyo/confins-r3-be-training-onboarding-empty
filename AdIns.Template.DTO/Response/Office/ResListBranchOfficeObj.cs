using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.Office;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Office
{
    public class ResListBranchOfficeObj : BaseResponseObj
    {
        public List<BranchOfficeObj> ListBranchObj { get; set; }
    }
}

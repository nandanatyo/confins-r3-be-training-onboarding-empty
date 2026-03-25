using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Res.Office
{
    public class ResListOfficeMainBranchObj : BaseResponseObj
    {
        public List<ResOfficeMainBranchObj> ListOfficeMainBranch { get; set; }
    }
}

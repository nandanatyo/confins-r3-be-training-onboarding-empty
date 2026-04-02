using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.RefMaster
{
    public class ResListRefMasterObj : BaseResponseObj
    {
        public List<DropdownRefMasterObj> DropdownRefMaster { get; set; }
    }
}

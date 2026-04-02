using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.RefOffice
{
    public class ResListRefOfficeObj : BaseResponseObj
    {
        public List<DropdownRefOfficeObj> DropdownRefOffice { get; set; }
    }
}

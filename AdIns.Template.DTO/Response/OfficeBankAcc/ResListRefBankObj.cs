using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.OfficeBankAcc
{
    public class ResListOfficeBankAccObj : BaseResponseObj
    {
        public List<DropdownOfficeBankAccObj> DropdownOfficeBankAcc { get; set; }
    }
}

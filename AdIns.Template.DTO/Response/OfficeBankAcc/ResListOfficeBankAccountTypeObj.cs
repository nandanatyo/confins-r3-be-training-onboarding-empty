using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.OfficeBankAcc
{
    public class ResListOfficeBankAccountTypeObj : BaseResponseObj
    {
        public List<ResOfficeBankAccountTypeObj> ListOfficeBankAccountType {  get; set; }
    }
}

using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Office
{
    public class ReqUpdOfficeObj: BaseRequestObj
    {
        public string OfficeCode { get; set; }
        public string OfficeName { get; set; }
        public bool MainBranch { get; set; }
        public string OfficeParentCode { get; set; }
        public string OfficeAddress { get; set; }
        public string OfficePhoneNumber { get; set; }
        public long RefZipcodeId { get; set; }
        public List<ReqOfficeEmployeeObj> OfficeEmployees { get; set; }
    }
}

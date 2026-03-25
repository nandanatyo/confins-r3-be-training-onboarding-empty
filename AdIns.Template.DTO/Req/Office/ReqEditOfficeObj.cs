using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Req.Office
{
    public class ReqEditOfficeObj : BaseRequestObj
    {
        public string OfficeCode { get; set; }
        public string OfficeName { get; set; }
        public bool MainBranch { get; set; }
        public long? OfficeParentId { get; set; }
        public string OfficeAddress { get; set; }
        public string OfficePhoneNumber { get; set; }
        public long RefZipcodeId { get; set; }

        public List<ReqOfficeEmployeeObj> Employees { get; set; }
    }
}

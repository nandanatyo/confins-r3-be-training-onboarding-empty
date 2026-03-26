using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.request.office
{
    public class ReqAddEditOfficeObj : BaseRequestObj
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

    public class ReqOfficeEmployeeObj
    {
        public string EmployeeCode { get; set; }
    }
}
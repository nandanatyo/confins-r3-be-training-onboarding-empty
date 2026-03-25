using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Office
{
    public class ReqAddOfficeObj : BaseRequestObj
    {
        public string OfficeName { get; set; }
        public bool MainBranch { get; set; }
        public string OfficeParentCode { get; set; }
        public string OfficeAddress { get; set; }
        public string OfficePhoneNumber { get; set; }
        public long RefZipcodeId { get; set; }
        public List<ReqOfficeEmployeeObj> OfficeEmployees { get; set; }
    }
}

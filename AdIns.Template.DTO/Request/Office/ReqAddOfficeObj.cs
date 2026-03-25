using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Office
{
    public class ReqAddOfficeObj
    {
        public int OfficeCode { get; set; }
        public string OfficeName { get; set; }
        public string OfficeAddress { get; set; }
        public string OfficePhoneNumber { get; set; }
        public long OfficeParentId { get; set; }
        public bool MainBranch { get; set; }
        public bool IsActive { get; set; }
        public long RefZipcodeId { get; set; }
    }
}

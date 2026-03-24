using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.EmployeeFamily
{
    public class ReqEmployeeFamilyObj : BaseRequestObj
    {
        public long RefFamilyRelationId { get; set; }
        public string FamilyName { get; set; }
        public string FamilyAddress { get; set; }
        public string FamilyPhoneNumber { get; set; }
    }
}

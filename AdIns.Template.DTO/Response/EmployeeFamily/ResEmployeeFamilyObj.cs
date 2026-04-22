using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.EmployeeFamily
{
    public class ResEmployeeFamilyObj : BaseResponseObj
    {
        public long EmployeeFamilyId { get; set; }
        public long EmployeeId { get; set; }
        public string FamilyName { get; set; }
        public long RefFamilyRelationId { get; set; }
        public string FamilyRelationName { get; set; }
        public string FamilyAddress { get; set; }
        public string FamilyPhoneNumber { get; set; }
    }
}

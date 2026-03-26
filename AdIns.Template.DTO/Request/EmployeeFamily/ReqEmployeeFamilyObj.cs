using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.EmployeeFamily
{
    public class ReqEmployeeFamilyObj: BaseRequestObj
    {
        public string FamilyName { get; set; }
        public long RefFamilyRelationId { get; set; }
        //public long EmployeeId { get; set; }
        public string FamilyAdress { get; set; }
        public string FamilyPhoneNumber { get; set; }
    }
}
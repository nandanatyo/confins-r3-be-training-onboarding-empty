using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.DataModel.Base;
using AdIns.Template.DTO.request.employee;

namespace AdIns.Template.DTO.response.employee
{
    public class ResEmployeeObj : BaseResponseObj
    {
        public long EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string ContractStatus { get; set; }
        public string EmployeeStatus { get; set; }
        public string AssignedStatus { get; set; }
        public DateTime JoinDt { get; set; }

        public long? OfficeId { get; set; }
        public string OfficeName { get; set; }
        public string KtpNo { get; set; }
        public string Gender { get; set; }
        public bool IsMarried { get; set; }
        public string EmployeeAddress { get; set; }
        public string EmployeePhoneNumber { get; set; }
        public long RefZipcodeId { get; set; }

        // public string Zipcodee { get; set; }

        public List<ResEmployeeTaxObj> Taxes { get; set; }
        public List<ReqEmployeeFamilyObj> Families { get; set; }
        public ResZipcodeObj Zipcodetest { get; set; }

    }
}
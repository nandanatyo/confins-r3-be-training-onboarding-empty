using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Response.EmployeeFamily;
using AdIns.Foundation.DTO.Response.RefZipCode;

namespace AdIns.Template.DTO.Response.Employee
{
    public class ResEmployeeObj : BaseResponseObj
    {
        public long EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }
        public long? OfficeId { get; set; }
        public string KtpNo { get; set; }
        public string Gender { get; set; }
        public bool IsMarried { get; set; }
        public string JoinDt { get; set; }
        public string EmployeeAddress { get; set; }
        public string EmployeePhoneNumber { get; set; }
        public string EmployeeStatus { get; set; }
        public string ContractStatus { get; set; }
        public string AssignedStatus { get; set; }
        public long RefZipcodeId { get; set; }
        public string Zipcode { get; set; }
        public string Kecamatan { get; set; }
        public string Kelurahan { get; set; }
        public string Kota { get; set; }
        public string OfficePlacement { get; set; }
        public ResListEmployeFamilyObj ListEmployeeFamilies { get; set; }
    }
}

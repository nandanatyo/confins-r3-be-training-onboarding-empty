using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.EmployeeFamily;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Employee
{
    public class ReqAddEditEmployeeObj : BaseRequestObj
    {
        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }
        public long? OfficeId { get; set; }
        public string KtpNo { get; set; }
        public string Gender { get; set; }
        public bool IsMarried { get; set; }
        public DateTime JoinDt { get; set; }
        public string EmployeeAddress { get; set; }
        public string EmployeePhoneNumber { get; set; }
        public string? EmployeeStatus { get; set; }
        public string? ContractStatus { get; set; }
        public string? AssignedStatus { get; set; }
        public long RefZipcodeId { get; set; }
        public ReqListEmployeeFamilyObj ListEmployeeFamilies { get; set; }
    }
}
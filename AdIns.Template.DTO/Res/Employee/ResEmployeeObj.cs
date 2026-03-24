using AdIns.DataModel.Base;
using System;

namespace AdIns.Template.DTO.Res.Employee
{
    public class ResEmployeeObj : BaseResponseObj
    {
        public long EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public long OfficeId { get; set; }
        public string KtpNo { get; set; }
        public string Gender { get; set; }
        public bool IsMarried { get; set; }
        public DateTime JoinDate { get; set; }
        public string EmployeeAddress { get; set; }
        public string EmployeeStatus { get; set; }
        public string ContractStatus { get; set; }
        public string AssignedStatus { get; set; }
        public long RefZipCodeId { get; set; }
    }
}
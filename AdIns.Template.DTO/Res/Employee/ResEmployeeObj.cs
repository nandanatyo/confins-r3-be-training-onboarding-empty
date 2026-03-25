using AdIns.DataModel.Base;
using AdIns.Template.DTO.Req.EmployeeFamily;
using AdIns.Template.DTO.Res.EmployeeFamily;
using AdIns.Template.DTO.Res.Office;
using AdIns.Template.DTO.Res.RefZipCode;
using System;
using System.Collections.Generic;

namespace AdIns.Template.DTO.Res.Employee
{
    public class ResEmployeeObj : BaseResponseObj
    {
        public long EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeePhoneNumber { get; set; }
        public string KtpNo { get; set; }
        public string Gender { get; set; }
        public bool IsMarried { get; set; }
        public DateTime JoinDt { get; set; }
        public string EmployeeAddress { get; set; }
        public string EmployeeStatus { get; set; }
        public string ContractStatus { get; set; }
        public string AssignedStatus { get; set; }
        public ResOfficeObj? Office { get; set; }
        public ResRefZipCodeObj RefZipCode { get; set; }
        public List<ResEmployeeFamilyObj> EmployeeFamilies { get; set; }
    }
}
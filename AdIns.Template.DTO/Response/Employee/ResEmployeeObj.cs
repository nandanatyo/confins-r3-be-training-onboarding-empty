using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.EmployeeFamily;
using AdIns.Template.DTO.Response.EmployeeFamily;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Employee
{
    public class ResEmployeeObj : BaseResponseObj
    {
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string KtpNo { get; set; }
        public bool IsMarried { get; set; }
        public char Gender { get; set; }
        public DateTime JoinDt { get; set; }
        public string EmployeeAddress { get; set; }
        public string EmployeePhoneNumber { get; set; }
        public long RefZipCodeId { get; set; }
        public string ZipCode { get; set; }
        public string Kecamatan { get; set; }
        public string Kelurahan { get; set; }
        public string Kota { get; set; }
        public string ContractStatus { get; set; }
        public string EmployeeStatus { get; set; }
        public string AssignedStatus { get; set; }
        public string? OfficePlacement { get; set; }
        public List<ResEmployeeFamilyObj> Families { get; set; }
    }
}

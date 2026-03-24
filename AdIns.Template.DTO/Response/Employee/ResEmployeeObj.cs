using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.EmployeeFamily;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Employee
{
    public class ResEmployeeObj : BaseResponseObj
    {
        public long EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }
        public string KtpNo { get; set; }
        public string Gender { get; set; }
        public bool IsMarried { get; set; }
        public DateTime JoinDate { get; set; }
        public string EmployeeAddress { get; set; }
        public string EmployeePhoneNumber { get; set; }
        public long RefZipcodeId { get; set; }
        public string Zipcode { get; set; }
        public string Kecamatan {  get; set; }
        public string Kelurahan { get; set; }
        public string Kota {  get; set; }
        public string ContractStatus { get; set; }
        public string AssignedStatus { get; set; }
        public string? OfficePlacement { get; set; }
        public List<ReqEmployeeFamilyObj> Families { get; set; }
    }
}

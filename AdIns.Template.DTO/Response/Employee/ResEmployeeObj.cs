using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.EmployeeFamily;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Employee
{
    public class ResEmployeeObj : BaseResponseObj
    {
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public bool IsMarried { get; set; }
        public DateTime JoinDate { get; set; }
        public string PhoneNumber { get; set; }
        public string Kecamatan { get; set; }
        public string Kota { get; set; }
        public string KtpNumber { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public string Zipcode { get; set; }
        public long ZipcodeId { get; set; }
        public string Kelurahan { get; set; }
        public string ContractStatus { get; set; }
        public string EmployeeStatus { get; set; }
        public string AssignedStatus { get; set; }
        public string OfficePlacement { get; set; }
        public List<EmployeeFamilyObj> FamilyInformationList { get; set; }
    }
}

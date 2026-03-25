using AdIns.DataModel.Base;
using AdIns.Template.DTO.response.employeefamily;
using AdIns.Template.DTO.response.zipcode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.response.employee
{
    public class ResEmployeeObj : BaseResponseObj
    {
        public string EmployeeCode { get; set; }
        public long EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeePhoneNumber { get; set; }
        public string KtpNo { get; set; }
        public bool IsMarried { get; set; }
        public string Gender { get; set; }
        public DateTime JoinDt { get; set; }
        public string EmployeeAddress { get; set; }
        public long RefZipcodeId { get; set; }
        public string Zipcode { get; set; }
        public string Kecamatan { get; set; }
        public string Kelurahan { get; set; }
        public string Kota { get; set; }
        public string EmployeeStatus { get; set; }
        public string ContractStatus { get; set; }
        public string AssignedStatus { get; set; }
        public string OfficeName { get; set; }
        public List<ResEmployeeFamily>  ListEmployeeFamily { get; set; }
    }
}

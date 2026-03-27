using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.Employee
{
    public class ResEmployeeObj : BaseResponseObj
    {
        public long EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string KtpNo { get; set; }
        public bool Married { get; set; }
        public string Gender { get; set; }
        public DateTime JoinDate { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }

        public string Zipcode { get; set; }
        public string Kecamatan { get; set; }
        public string Kelurahan { get; set; }
        public string Kota { get; set; }

        public long RefZipcodeId { get; set; }
        public long? OfficeId { get; set; }

        public string ContractStatus { get; set; }
        public string EmployeeStatus { get; set; }
        public string AssignedStatus { get; set; }

        public List<ResEmployeeFamilyObj> Families { get; set; }
    }
}
using AdIns.DataModel.Base;
using AdIns.Foundation.DTO.Response.CustAddr;
using AdIns.Foundation.DTO.Response.RefAttr;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Res.EmployeeFamily;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Res.Employee
{
    public class ResEmployeeAndFamilyObj : BaseResponseObj
    {
        public long EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime JoinDt { get; set; }
        public string EmployeePhoneNumber { get; set; }
        public string ContractStatus { get; set; }
        public string AssignedStatus { get; set; }
        public string EmployeeStatus { get; set; }
        public string OfficeName { get; set; }
        public string KtpNo { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeAddress { get; set; }
        public string Gender { get; set; }
        public Boolean IsMarried { get; set; }
        public long RefZipcodeId { get; set; }
        public string Zipcode { get; set; }
        public string Kecamatan { get; set; }
        public string Kelurahan { get; set; }
        public string Kota { get; set; }
        public List<ResEmployeeFamilyObj> EmployeeFamilies { get; set; }
        //public List<RefFamilyRelation> RefFamilyRelations { get; set; }
    }
}

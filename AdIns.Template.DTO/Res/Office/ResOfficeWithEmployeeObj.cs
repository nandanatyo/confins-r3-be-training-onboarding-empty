using AdIns.DataModel.Base;
using AdIns.Template.DTO.Res.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Res.Office
{
    public class ResOfficeWithEmployeeObj : BaseResponseObj
    {
        public long OfficeId { get; set; }
        public string OfficeCode { get; set; }
        public string OfficeName { get; set; }
        public bool MainBranch { get; set; }
        public string OfficeAddress { get; set; }
        public string OfficePhoneNumber { get; set; }
        public string Zipcode { get; set; }
        public long RefZipcodeId { get; set; }
        public string Kecamatan { get; set; }
        public string Kelurahan { get; set; }
        public string Kota { get; set; }
        public List<ResOfficeEmployeeObj> Employees { get; set; }
        public List<ResOfficeMemberObj> OfficeMembers { get; set; }
    }
}

using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Office
{
    public class ResOfficeObj : BaseResponseObj
    {
        public string OfficeCode { get; set; }
        public string OfficeName { get; set; }
        public bool MainBranch { get; set; }
        public long? OfficeParentId { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public long ZipcodeId { get; set; }
        public string Zipcode { get; set; }
        public string Kelurahan { get; set; }
        public string Kecamatan { get; set; }
        public string Kota { get; set; }
        public List<EmployeeInformationObj> ListEmployeeInformationObj { get; set; }

    }
}

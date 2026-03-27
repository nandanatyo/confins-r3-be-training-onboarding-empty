using System.Collections.Generic;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.Office
{
    public class ResOfficeObj : BaseResponseObj
    {
        public long OfficeId { get; set; }
        public string OfficeCode { get; set; }
        public string OfficeName { get; set; }
        public bool MainBranch { get; set; }
        public long? OfficeParentId { get; set; }

        public string OfficeAddress { get; set; }
        public string OfficePhoneNumber { get; set; }

        public long RefZipcodeId { get; set; }
        public string Zipcode { get; set; }
        public string Kecamatan { get; set; }
        public string Kelurahan { get; set; }
        public string Kota { get; set; }

        public string OfficeParentName { get; set; }

        public List<ResOfficeEmployeeObj> Employees { get; set; }
        public List<ResOfficeChildObj> OfficeMembers { get; set; }
    }
}
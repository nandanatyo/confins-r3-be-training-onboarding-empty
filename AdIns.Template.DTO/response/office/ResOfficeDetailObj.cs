using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.DataModel.Base;
using AdIns.Template.DTO.response.employee;

namespace AdIns.Template.DTO.response.office
{
    public class ResOfficeDetailObj : BaseResponseObj
    {
        public string OfficeCode { get; set; }
        public string OfficeName { get; set; }
        public bool MainBranch { get; set; }
        public long OfficeParentId { get; set; }
        public string OfficeParentCode { get; set; }
        public string OfficeParentName { get; set; }
        public string OfficeAddress { get; set; }
        public string OfficePhoneNumber { get; set; }
        public long RefZipcodeId { get; set; }

        public string Zipcode { get; set; }
        public string Kelurahan { get; set; }
        public string Kecamatan { get; set; }
        public string Kota { get; set; }
    }
}
using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Office
{
    public class ResOfficeObj : BaseResponseObj
    {
        public long OfficeId { get; set; }
        public string OfficeCode { get; set; }
        public string OfficeName { get; set; }
        public bool MainBranch { get; set; }
        public long? OfficeParentId { get; set; }
        public bool IsActive { get; set; }
        public string OfficeAddress { get; set; }
        public string OfficePhoneNumber { get; set; }
        public long RefZipcodeId { get; set; }
        public string Zipcode { get; set;}
        public string Kecamatan { get; set; }

        public string Kelurahan { get; set; }

        public string Kota { get; set; }
    }
}

using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.Office;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Office
{
    public class ResOfficeObj : BaseResponseObj
    {
        public string OfficeCode { get; set; }
        public string OfficeName { get; set; }
        public bool IsMainBranch { get; set; }
        public long? OfficeParentId { get; set; }
        public string OfficeAddress { get; set; }
        public string OfficePhoneNumber { get; set; }
        public string ZipCode { get; set; }
        public string Kecamatan { get; set; }
        public string Kelurahan { get; set; }
        public string Kota { get; set; }
        public List<ReqAddEditEmployeeInOfficeObj> Employees { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.Office
{
    public class ResOfficeChildObj : BaseResponseObj
    {
        public long OfficeId { get; set; }
        public string OfficeCode { get; set; }
        public string OfficeName { get; set; }
        public string OfficeAddress { get; set; }
    }
}
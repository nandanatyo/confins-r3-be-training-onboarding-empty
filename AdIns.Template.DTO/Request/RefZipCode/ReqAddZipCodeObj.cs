using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.RefZipCode
{
    public class ReqAddZipCodeObj : BaseRequestObj
    {
        public string ZipCode { get; set; }
        public string Kecamatan {  get; set; }
        public string Kelurahan { get; set; }
        public string City { get; set; }

    }
}

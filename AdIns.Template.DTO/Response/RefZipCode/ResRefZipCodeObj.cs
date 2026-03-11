using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.RefZipCode
{
    public class ResRefZipCodeObj
    {
        public long RefZipCodeId { get; set; }
        public string ZipCode { get; set; }
        public string Kecamatan { get; set; }
        public string Kelurahan { get; set; }
        public string City { get; set; }
    }
}

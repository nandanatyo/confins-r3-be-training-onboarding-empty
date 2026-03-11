using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Responses.RefZipcode
{
    public class ResRefZipcodeObj : BaseResponseObj
    {
        public long RefZipcodeId { get; set; }
        public string Zipcode { get; set; }
        public string Kecamatan {  get; set; }
        public string Kelurahan { get; set; }
        public string City { get; set; }
    }
}

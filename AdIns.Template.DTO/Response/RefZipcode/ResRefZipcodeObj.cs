using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.RefZipcode
{
    public class ResRefZipcodeObj: BaseResponseObj
    {
        public long RefZipcodeId { get; set; }
        public string Zipcode { get; set; }
        public string Kecamatan { get; set; }
        public string Kelurahan { get; set; }
        public string Kota { get; set; }
        public bool IsActive { get; set; }
    }
}

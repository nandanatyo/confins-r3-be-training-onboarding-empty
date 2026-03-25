using AdIns.DataModel.Base;
using AdIns.Foundation.DTO.Response.RefZipCode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Res.RefZipCode
{
    public class ResListRefZipcodeObj : BaseResponseObj
    {
        public List<ResRefZipCodeObj> RefZipcodes { get; set; }
    }
}

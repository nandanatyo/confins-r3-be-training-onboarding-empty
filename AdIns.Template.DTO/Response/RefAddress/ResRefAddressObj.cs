using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.RefAddress
{
    public class ResRefAddressObj : BaseResponseObj
    {
        public long RefAddressId { get; set; }
        public string RefAddressName { get; set; }
        public string RefAddressCode { get; set; }
    }
}

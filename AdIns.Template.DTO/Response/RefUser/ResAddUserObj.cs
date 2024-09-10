using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.RefUser
{
    public class ResAddUserObj : BaseResponseObj
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
    }
}

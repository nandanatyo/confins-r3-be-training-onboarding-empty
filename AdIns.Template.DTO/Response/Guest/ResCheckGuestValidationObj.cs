using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Guest
{
    public class ResCheckGuestValidationObj : BaseResponseObj
    {
        public ResCheckGuestValidationObj() : base() { }
        public bool validationCheck { get; set; }
    }

}

using AdIns.DataModel.Base;
using AdIns.Foundation.DTO.Response.DMS.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Generic
{
    public class ResponseSuccessObj : BaseResponseObj
    {
        public ResponseSuccessObj()
        {
            base.StatusCode = "200";
            base.Message = "Success";
            base.ErrorMessages = null;
            base.HeaderObj = new HeaderObj
            {
                StatusCode = "200",
                Message = "Sucess"
            };
        }
    }
}

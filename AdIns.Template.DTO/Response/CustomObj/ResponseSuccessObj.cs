using AdIns.DataModel.Base;
using AdIns.Foundation.DTO.Response.DMS.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.CustomObj
{
    public class ResponseSuccessObj : BaseResponseObj
    {
        public ResponseSuccessObj()
        {
            this.StatusCode = "200";
            this.Message = "Success";
            this.ErrorMessages = null;
            base.HeaderObj = new HeaderObj()
            {
                StatusCode = "200",
                Message = "Success"
            };
        }
    }
}

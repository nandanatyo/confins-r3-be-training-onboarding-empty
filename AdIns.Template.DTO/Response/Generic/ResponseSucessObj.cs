using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Generic
{
    public class ResponseSucessObj : BaseResponseObj
    {
        public ResponseSucessObj ()
        {
            base.StatusCode = "200";
            base.Message = "Sucess";
            base.ErrorMessages = null;
            base.HeaderObj = new HeaderObj
            {
                StatusCode = "200",
                Message = "Sucess"
            };
        }
    }
}

using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.General
{
    public class ResSuccessObj : BaseResponseObj
    {
        public ResSuccessObj()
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

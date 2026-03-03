using System;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.General
{
    public class ResSuccessObj : BaseResponseObj
    {
        public ResSuccessObj()
        {
            base.StatusCode = "200";
            base.Message = "Success";
            base.ErrorMessages = null;
        }
    }
}


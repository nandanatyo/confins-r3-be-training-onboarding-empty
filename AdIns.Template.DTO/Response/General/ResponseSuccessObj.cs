using System;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.General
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
				Message = "Success"
			};
		}
	}
}


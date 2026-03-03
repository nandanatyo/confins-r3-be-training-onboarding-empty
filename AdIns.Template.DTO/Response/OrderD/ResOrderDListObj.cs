using System;
using System.Collections.Generic;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.OrderD
{
	public class ResOrderDListObj: BaseResponseObj
    {
		public List<ResOrderDObj> listOrderD { get; set; }
	}
}


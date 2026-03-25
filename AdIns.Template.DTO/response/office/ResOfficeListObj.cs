using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.response.office
{
    public class ResOfficeListObj : BaseResponseObj
    {
         public List<ResOfficeObj> OfficeList { get; set; }
    }
}
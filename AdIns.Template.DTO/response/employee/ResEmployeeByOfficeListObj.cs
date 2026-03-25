using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.response.employee
{
    public class ResEmployeeByOfficeListObj : BaseResponseObj
    {
         public List<ResEmployeeByOfficeObj> EmployeeList { get; set; }
    }
}
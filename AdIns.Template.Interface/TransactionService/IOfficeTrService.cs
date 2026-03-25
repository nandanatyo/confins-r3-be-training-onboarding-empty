using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Req.Office;
using AdIns.Template.DTO.Res.Office;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IOfficeTrService
    {
        public Task<ResOfficeObj> AddOfficeAndEmployees(ReqAddOfficeAndEmployeesObj req);
        //public Task<ResOfficeObj> EditOfficeAndEmployees(ReqAddOfficeAndEmployeesObj req);
    }
}

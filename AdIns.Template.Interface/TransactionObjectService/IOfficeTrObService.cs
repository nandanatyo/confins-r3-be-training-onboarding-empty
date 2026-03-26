using AdIns.Template.DTO.Req.Generic;
using AdIns.Template.DTO.Res.Office;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOfficeTrObService
    {
        public Task<ResListEmployeeByOfficeObj> GetListEmployeeByOfficeId(ReqByIdObj req);
        public Task<ResListOfficeObj> GetAllChildOffices(ReqByIdObj req);
        public Task<ResListOfficeObj> GetAllParentOffices();
        public Task<ResOfficeAndEmployeesObj> GetOfficeByOfficeId(ReqByIdObj req);
    }
}

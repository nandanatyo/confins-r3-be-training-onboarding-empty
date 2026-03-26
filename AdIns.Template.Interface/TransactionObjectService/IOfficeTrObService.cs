using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.Office;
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

        public Task<ResListOfficeObj> GetAllParentOffices();
        public Task<ResListOfficeObj> GetAllChildOffices(ReqByIdObj req);

        public Task<ResOfficeAndEmployeeObj> GetOfficeByOfficeId(ReqByIdObj req);
    }
}
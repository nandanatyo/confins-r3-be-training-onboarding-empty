using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Family;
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
        Task<ResGetOfficeByIdObj> GetOfficeById(long id);
        Task<ResListParentOfficeObj> GetAllParentOffices();
        Task<ResListEmployeeInOfficeObj> GetAllEmployeesInOffice(ReqByIdObj request);
        Task<ResListOfficeMemberObj> GetAllChildOffices(ReqByIdObj request);

    }
}

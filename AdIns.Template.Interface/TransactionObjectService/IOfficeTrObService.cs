using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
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
        Task<ResListOfficeMemberObj> GetAllChildOffices(ReqByCodeObj request);
        Task<bool> CheckOfficeNameExists(ReqByNameObj request);
        Task<Office> GetOfficeByOfficeCode(ReqByCodeObj request);
        Task<ResOfficeAndEmployeeDetailsObj> GetOfficeByOfficeCodeDisplay(ReqByCodeObj request);
        Task<ResListOfficeParentObj> GetAllParentOffices();
    }
}

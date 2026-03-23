using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.Office;
using AdIns.Template.DTO.Response.Office.AdIns.Template.DTO.Response.Office;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOfficeTrObService
    {
        Task<ResListOfficeObj> GetAllBranchOfficeByParentId(ReqByIdObj req);

        Task<ResListOfficeObj> GetAllParentOffice();

        Task<ResOfficeDetailObj> GetOfficeByCode(ReqByCodeObj req);
    }
}

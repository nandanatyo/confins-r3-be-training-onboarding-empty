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
        Task<List<ResOfficeListObj>> GetAllBranchOfficeByParentId(ReqByIdObj req);

        Task<List<ResOfficeListObj>> GetAllParentOffice();

        Task<ResOfficeDetailObj> GetOfficeByCode(ReqByCodeObj req);
    }
}

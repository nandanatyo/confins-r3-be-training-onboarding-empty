using AdIns.Foundation.DTO.CustomObj.RefTaxOffice;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.RefTaxScheme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefTaxSchemeTrObService
    {
        Task<ResRefTaxSchemeObj> GetRefTaxSchemeByTaxSchemeId(ReqByIdObj req);
        Task<ResRefTaxSchemeObj> GetRefTaxSchemeByStatus(ReqByCodeObj req);
        Task<List<RefTaxSchemeObj>> GetRefTaxSchemesByStatus(ReqByCodeObj req);
        Task<ResListRefTaxSchemeObj> GetAllRefTaxScheme();
    }
}

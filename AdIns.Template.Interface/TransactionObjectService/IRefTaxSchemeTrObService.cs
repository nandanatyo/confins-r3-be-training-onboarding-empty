using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Response.Reference;
using AdIns.Template.DTO.Response.TaxScheme;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefTaxSchemeTrObService
    {
        Task<ResListTaxSchemeObj> GetTaxSchemeByStatus(ReqContractStatusObj req);
    }
}

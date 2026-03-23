using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Response.Reference;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefTaxSchemeTrObService
    {
        List<ResTaxSchemeObj> GetTaxSchemeByStatus(ReqContractStatusObj req);
    }
}

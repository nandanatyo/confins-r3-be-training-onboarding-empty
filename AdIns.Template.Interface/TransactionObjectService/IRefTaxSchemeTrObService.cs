using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Res.RefTaxScheme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefTaxSchemeTrObService
    {
        Task<ResListRefTaxSchemeObj> GetRefTaxSchemeByContractStatus(ReqByStatusObj req);
        Task<ResListContractStatusObj> GetAllContractStatus();
    }
}

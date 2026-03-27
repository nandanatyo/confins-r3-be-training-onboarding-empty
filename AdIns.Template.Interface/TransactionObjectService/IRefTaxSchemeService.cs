using AdIns.Template.DataModel.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefTaxSchemeService
    {
        Task<List<string>> GetContractStatus();
        Task<List<EmpTaxScheme>> GetEmployeeTaxSchemes(long req);
        Task<List<RefTaxScheme>> GetEmployeeTaxSchemesByContract(string contractStatus);
    }
}

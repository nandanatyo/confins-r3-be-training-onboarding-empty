using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Template.DataModel;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface ILoanTrObService
{
    Task<LoanHeader> GetById(long id);
}
}
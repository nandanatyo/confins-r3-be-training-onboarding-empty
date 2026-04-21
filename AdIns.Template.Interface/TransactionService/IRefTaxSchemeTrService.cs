using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefTaxScheme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IRefTaxSchemeTrService
    {
        Task AddRefTaxScheme(ReqAddRefTaxSchemeObj req);
        Task DeleteRefTaxScheme(ReqByIdObj req);
    }
}

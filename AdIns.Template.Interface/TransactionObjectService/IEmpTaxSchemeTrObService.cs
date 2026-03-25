using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Res.EmpTaxScheme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IEmpTaxSchemeTrObService
    {
        Task<List<EmpTaxScheme>> GetEmpTaxSchemeByEmployeeId(ReqByIdObj req);
    }
}

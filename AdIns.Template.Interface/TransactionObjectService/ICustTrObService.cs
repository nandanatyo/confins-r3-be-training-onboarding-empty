using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Cust;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface ICustTrObService
    {
        Task<ResCustObj> GetCustById(ReqByIdObj request);
        Task<Cust> GetCustByFullName(ReqByNameObj request);
    }
}

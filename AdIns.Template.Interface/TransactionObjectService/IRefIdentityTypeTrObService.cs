using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.RefIdentityType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefIdentityTypeTrObService
    {
        Task<RefIdentityType> GetRefIdentityTypeByRefIdentityTypeId(ReqByIdObj req);
        Task<RefIdentityType> GetRefIdentityTypeByRefIdentityTypeCode(ReqByCodeObj req);
        Task<ResListRefIdentityTypeObj> GetAllRefIdentityTypeList();
    }
}

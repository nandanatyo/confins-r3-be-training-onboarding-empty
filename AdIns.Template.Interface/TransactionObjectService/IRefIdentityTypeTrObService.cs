using AdIns.DataModel.Generic;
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
        Task<ResIdentityTypeListObj> GetAllRefIdentityTypes();
    }
}

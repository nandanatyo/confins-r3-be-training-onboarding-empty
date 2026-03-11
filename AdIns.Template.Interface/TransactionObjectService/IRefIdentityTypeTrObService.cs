using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Response.RefIdentityType;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefIdentityTypeTrObService
    {
        Task<ResListRefIdentityTypeObj> GetAllRefIdentityType();
    }
}

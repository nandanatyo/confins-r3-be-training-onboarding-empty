using AdIns.Template.DTO.Response.identity_type;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefIdentityTypeTrObService
    {
        Task<ResListRefIdentityTypeObj> GetRefIdentityType();
    }
}
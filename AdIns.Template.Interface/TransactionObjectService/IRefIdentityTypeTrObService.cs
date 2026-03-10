using System.Threading.Tasks;
using AdIns.Template.DTO.Response.CustomObj;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
 
namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefIdentityTypeTrObService
    {
        Task<ResListRefIdentityTypeObj> GetRefIdentityType();
    }
}
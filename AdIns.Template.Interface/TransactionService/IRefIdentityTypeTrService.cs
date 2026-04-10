using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefAddr;
using AdIns.Template.DTO.Request.RefIdentityType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IRefIdentityTypeTrService
    {
        Task AddEditRefIdentityType(ReqAddEditRefIdentityTypeObj req);
        Task DeleteRefIdentityType(ReqByCodeObj req);
    }
}

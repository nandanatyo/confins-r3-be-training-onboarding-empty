using AdIns.Template.DTO.Request.GuestDocumentCheckLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IGuestDocumentCheckLogTrService
    {
        Task AddGuestDocumentCheckLog(ReqGuestDocumentCheckLogObj request);
        Task CheckValidationAndAddGuestDocumentCheckLog(ReqGuestDocumentCheckLogObj request);
    }
}

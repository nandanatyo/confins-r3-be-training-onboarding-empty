using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.Office;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IOfficeTrService
    {
        Task AddOffice(ReqAddOfficeObj req);
        Task EditOffice(ReqEditOfficeObj req);
    }
}
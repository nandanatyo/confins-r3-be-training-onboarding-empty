using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Template.DTO.request.office;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IOfficeTrService
    {
        Task AddEditOffice(ReqAddEditOfficeObj req);
    }
}
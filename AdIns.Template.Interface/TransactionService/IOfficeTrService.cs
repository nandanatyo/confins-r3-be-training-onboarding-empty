using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Office;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IOfficeTrService
    {
        Task AddEditOffice(ReqAddEditOfficeObj request);
    }
}

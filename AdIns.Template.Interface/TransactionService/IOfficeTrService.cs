using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.request.office;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IOfficeTrService
    {
        Task<Office> AddEditOffice(ReqAddEditOfficeObj req);
    }
}

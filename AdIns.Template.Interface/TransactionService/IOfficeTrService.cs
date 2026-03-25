using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Office;
using AdIns.Template.DTO.Response.Office;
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
        Task<ResOfficeObj> GetOfficeDetailView(long officeId);
        Task<string> GenerateOfficeCode();
    }
}

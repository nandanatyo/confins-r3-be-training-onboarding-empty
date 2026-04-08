using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Response.OfficeBankAcc;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Response.RefOffice;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefOfficeTrObService
    {
        Task<RefOffice> GetRefOfficeEntByRefOfficeId(ReqByIdObj req);
        Task<List<DropdownRefOfficeObj>> GetRefOfficeDropdown();
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Response.OfficeBankAcc;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Response.RefMaster;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefMasterTrObService
    {
        Task<RefMaster> GetRefMasterEntByMasterType(ReqByCodeObj req);
        Task<List<DropdownRefMasterObj>> GetRefMasterDropdown();
    }
}

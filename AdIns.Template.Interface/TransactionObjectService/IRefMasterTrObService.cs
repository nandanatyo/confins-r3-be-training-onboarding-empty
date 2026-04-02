using AdIns.Template.DTO.Response.RefMaster;
using AdIns.Template.DTO.Response.RefOffice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefMasterTrObService
    {
        Task<ResListRefMasterObj> GetAllRefMasterObj();
    }
}

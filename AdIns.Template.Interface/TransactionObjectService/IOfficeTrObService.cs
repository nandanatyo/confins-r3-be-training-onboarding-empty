using AdIns.Foundation.DTO.Response.RefOffice;
using AdIns.Template.DTO.Response.Office;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOfficeTrObService
    {
        Task<List<ResMainOfficeObj>> GetMainBranch();
    }
}

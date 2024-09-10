using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DTO.Request.RefUserOfRole;
using AdIns.Template.DTO.Response.RefUserOfRole;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface
{
    public interface IRefUserOfRoleService
    {
        Task<ResponseSuccessObj> AddUserOfRole(ReqAddUserOfRole request);
        Task<ResListRefUserOfRoleObj> GetListRefUserOfRole(ReqListUserOfRoleObj request);
    }
}

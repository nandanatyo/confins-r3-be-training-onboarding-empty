using AdIns.Foundation.DTO.Request.UserOrganization.RefRole;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.RefRole;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface
{
    public interface IRefRoleService
    {
        Task<RefRole> GetRefRoleByRoleCode(string roleCode);
        Task <RefRole> GetRefRoleForUpdateByRoleCode(string roleCode);
        Task<ResponseSuccessObj> AddRole(ReqAddRoleObj request);
        Task<ResponseSuccessObj> DeleteRole(ReqDeleteRoleObj request);
        Task<ResponseSuccessObj> UpdateRole(ReqUpdateRoleObj request);
    }
}

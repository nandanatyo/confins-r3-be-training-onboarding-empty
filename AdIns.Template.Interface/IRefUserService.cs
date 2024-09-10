using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.RefUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface
{
    public interface IRefUserService
    {
        Task<RefUser> GetRefUserByUserName(string userName);
        Task<RefUser> GetRefUserForUpdateByUserName(string userName);
        Task<ResponseSuccessObj> AddUser(ReqAddUserObj request);
        Task<ResponseSuccessObj> DeleteUser(ReqDeleteUserObj request);
        Task<ResponseSuccessObj> UpdateUser(ReqUpdateUserObj request);
    }
}

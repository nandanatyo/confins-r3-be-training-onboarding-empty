using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.DTO.Request.UserOrganization.RefRole;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Service.QueryService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.RefRole;
using AdIns.Template.Interface;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService
{
    public class RefRoleService : BaseService, IRefRoleService
    {

        private readonly TemplateContext context;
        private readonly IRepository repository;
        public RefRoleService(TemplateContext context, IHttpContextAccessor ContextAccessor, Func<BaseDbContext, IRepository> repository) : base(ContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
        }
        public async Task<RefRole> GetRefRoleByRoleCode(string roleCode)
        {
            RefRole role = new RefRole();
            role = await context.RefRole.Where(role => role.RoleCode == roleCode).AsNoTracking().FirstOrDefaultAsync();
            return role;
        }

        public async Task<RefRole> GetRefRoleForUpdateByRoleCode(string roleCode)
        {
            RefRole role = new RefRole();
            role = await context.RefRole.Where(role => role.RoleCode == roleCode).FirstOrDefaultAsync();
            return role;
        }
        [Decorate(typeof(TransactionHandler))]
        public async Task<ResponseSuccessObj> AddRole(ReqAddRoleObj request)
        {
            RefRole roleExisting = GetRefRoleByRoleCode(request.RoleCode).Result;
            if (roleExisting != null)
            {
                string[] err = { request.RoleCode };
                throw new AdInsCustomException(ExceptionConstant.DUPL_CODE);
            }

            RefRole newRole = new RefRole()
            {
                RoleCode = request.RoleCode,
                RoleName = request.RoleName,
                IsActive = CommonConstant.DEFAULT_ACTIVE_NEW_ROLE
            };

            await repository.AddAsync(newRole);
            await repository.SaveChangesAsync();
            ResponseSuccessObj response = new ResponseSuccessObj();

            return response;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResponseSuccessObj> DeleteRole(ReqDeleteRoleObj request)
        {
            RefRole roleExisting = GetRefRoleForUpdateByRoleCode(request.RoleCode).Result;
            if(roleExisting == null)
            {
                string[] err = {request.RoleCode};
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,err);
            }

            repository.Remove(roleExisting);
            await repository.SaveChangesAsync();
            ResponseSuccessObj response = new ResponseSuccessObj();

            return response;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResponseSuccessObj> UpdateRole(ReqUpdateRoleObj request)
        {
            RefRole roleExisting = GetRefRoleForUpdateByRoleCode(request.RoleCode).Result;
            if (roleExisting == null)
            {
                string[] err = { request.RoleCode };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }
            roleExisting.RoleName = request.RoleName;
            roleExisting.IsActive = request.IsActive;
            
            await repository.SaveChangesAsync();
            ResponseSuccessObj response = new ResponseSuccessObj();
            return response;
        }
    }
}

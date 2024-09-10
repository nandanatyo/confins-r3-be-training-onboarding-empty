using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.RefUserOfRole;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.RefUserOfRole;
using AdIns.Template.Interface;
using Decor;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService
{
    public class RefUserOfRoleService : BaseService , IRefUserOfRoleService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IRefUserService iRefUserService;
        private readonly IRefRoleService iRefRoleService;
        public RefUserOfRoleService(TemplateContext context,IRefUserService iRefUserService, IRefRoleService iRefRoleService,IHttpContextAccessor ContextAccessor, Func<BaseDbContext, IRepository> repository) : base(ContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRefUserService = iRefUserService;
            this.iRefRoleService = iRefRoleService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResponseSuccessObj> AddUserOfRole(ReqAddUserOfRole request)
        {
            // Check if the user exist to add the user's role
            RefUser userExisting = iRefUserService.GetRefUserForUpdateByUserName(request.UserName).Result;
            if(userExisting == null)
            {
                string[] err = {request.UserName};
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }

            request.ListRoles.ForEach(role =>
            {
                RefRole roleExist = iRefRoleService.GetRefRoleByRoleCode(role).Result;
                if(roleExist == null)
                {
                    string[] err = {role};
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,err);
                }
                RefUserOfRole refUserOfRole = new RefUserOfRole();
                refUserOfRole.RefRoles = roleExist;
                //{
                 //   RefRoles = roleExist
                    // RefUsers = userExisting
                //};
                // Added through the foreign key
                Console.WriteLine(refUserOfRole.RefRoles.RoleName);
                userExisting.RefUserOfRoles_RefUser.Add(refUserOfRole);
                // repository.Add(refUserOfRole);

            });
            await repository.SaveChangesAsync();

            ResponseSuccessObj response = new ResponseSuccessObj();

            return response;
        }

        public async Task<ResListRefUserOfRoleObj> GetListRefUserOfRole(ReqListUserOfRoleObj request)
        {
            ResListRefUserOfRoleObj response = new ResListRefUserOfRoleObj();
            response.ListRefUserOfRoles = (from userOfRole in context.RefUserOfRoles
                        join ru in context.RefUser
                        on userOfRole.RefUserId equals ru.RefUserId
                        let role = (from rr in context.RefRole
                                    where rr.RefRoleId == userOfRole.RefRoleId 
                                    select rr).ToList()
                        where (!string.IsNullOrEmpty(request.UserName)? ru.UserName == request.UserName : ru.UserName == ru.UserName)
                        select new ListRefUserOfRoleObj
                        {
                            UserName = ru.UserName,
                            ListRoleOfUser = role.Select(role => new ListRoleOfUserObj
                            {
                                RoleCode = role.RoleCode,
                                RoleName = role.RoleName
                            }).ToList()
                        }
                        ).ToList();

            return response;
        }
    }
}

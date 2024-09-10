using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.DataAccess.Repository;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.RefUser;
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
    public class RefUserService : BaseService, IRefUserService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        public RefUserService(TemplateContext context, IHttpContextAccessor ContextAccessor, Func<BaseDbContext, IRepository> repository) : base(ContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        // RefUser -> pakai yang entities
        public async Task<RefUser> GetRefUserByUserName (string userName)
        {
            RefUser user = new RefUser();
            //Jika read gunakan AsNoTracking cuz it doesn't changed
            user = await context.RefUser.Where(x => x.UserName == userName).AsNoTracking().FirstOrDefaultAsync();

            return user;
        }

        public async Task<RefUser> GetRefUserForUpdateByUserName(string userName)
        {
            RefUser user = new RefUser();
            user = await context.RefUser.Where(x => x.UserName == userName).FirstOrDefaultAsync();

            return user;
        }

        // CUD
        [Decorate(typeof(TransactionHandler))]
        public async Task<ResponseSuccessObj> AddUser(ReqAddUserObj request)
        {
            // Validation di dto
            // Because it's Task needed .Result to get the result
            RefUser userExisting = GetRefUserByUserName(request.UserName).Result;
            if(userExisting != null)
            {
                // Cek di errormessage.json ada parameter yang harus diisi, kalau ada pakai string[] masukin ke sebelah exceptionconstant
                string[] err = {request.UserName};
                throw new AdInsCustomException(ExceptionConstant.DUPL_USER_NAME,err);
            }
            RefUser newUser = new RefUser()
            {
                UserName = request.UserName,
                Password = request.Password,
                IsActive = CommonConstant.DEFAULT_ACTIVE_NEW_USER
            };
            await repository.AddAsync(newUser);
            await repository.SaveChangesAsync();

            ResponseSuccessObj response = new ResponseSuccessObj();

            

            return response;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResponseSuccessObj> DeleteUser(ReqDeleteUserObj request)
        {
            RefUser refUser = GetRefUserForUpdateByUserName(request.UserName).Result;
            if(refUser == null)
            {
                string[] err = {request.UserName};
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,err);
            }
            repository.Remove(refUser);
            await repository.SaveChangesAsync();

            ResponseSuccessObj response = new ResponseSuccessObj();
            return response;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResponseSuccessObj> UpdateUser(ReqUpdateUserObj request)
        {
            RefUser userExisting = GetRefUserForUpdateByUserName(request.UserName).Result;
            if(userExisting == null)
            {
                string[] err = { request.UserName };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }
            userExisting.UserName = request.UserNameNew;
            userExisting.Password = request.Password;

            await repository.SaveChangesAsync();
            ResponseSuccessObj response = new ResponseSuccessObj();
            
            return response;
        }
    }
}

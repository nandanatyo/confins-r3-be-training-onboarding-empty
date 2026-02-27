using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefAddress;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class RefAddrTrService : BaseService, IRefAddrTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly IRefAddrTrObService iRefAddrTrObService;

        public RefAddrTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository, IRefAddrTrObService iRefAddrTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRefAddrTrObService = iRefAddrTrObService;
        }
        [Decorate(typeof(TransactionHandler))]
        public async Task AddRefAddr(ReqAddRefAddrObj request)
        {
            ReqByNameObj req = new ReqByNameObj()
            {
                name = request.RefAddrName
            };

            RefAddr currentRefAddr = iRefAddrTrObService.GetRefAddrByName(req).Result;

            if (currentRefAddr != null)
            {
                //THROW ERROR
            }
            //if (request.IsParent == false)
            //{
            //    ReqByIdObj reqById = new ReqByIdObj()
            //    {
            //        Id = request.ParentId
            //    };
            //    ResCategoryObj categoryObj = await iCategoryTrObService.GetCategoryById(reqById);
            //    if (categoryObj != null)
            //    {
            //        //throw error

            //    }

            //}
            RefAddr newRefAddr = new RefAddr()
            {
                RefAddrName = request.RefAddrName,
                RefAddrCode = request.RefAddrCode
            };


            //if (request.IsParent == false)
            //{
            //    newRefAddr.ParentId = request.ParentId;
            //}
            try
            {
                await repository.AddAsync(newRefAddr);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }

        }
    }
}

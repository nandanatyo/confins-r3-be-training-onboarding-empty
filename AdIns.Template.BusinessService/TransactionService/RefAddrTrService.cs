using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefAddr;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.RefAddr;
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
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IRefAddrTrObService iRefAddrTrObService;

        public RefAddrTrService(TemplateContext context,
                IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext,
                IRepository> repository,
                IRefAddrTrObService iRefAddrTrObService)
                : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRefAddrTrObService = iRefAddrTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddRefAddr(ReqAddRefAddrObj Req)
        {
            ReqByNameObj reqName = new ReqByNameObj()
            {
                name = Req.RefAddrName,
            };

            RefAddr currentRefAddrName = iRefAddrTrObService.GetRefAddrByName(reqName).Result;

            if (currentRefAddrName != null)
            {
                // throw error
                throw new Exception("Name tidak terdaftar");
            }
            ReqByCodeObj reqCode = new ReqByCodeObj()
            {
                code = Req.RefAddrCode,
            };

            RefAddr currentRefAddrCode = iRefAddrTrObService.GetRefAddrByCode(reqCode).Result;

            if (currentRefAddrCode != null)
            {
                // throw error
                throw new Exception("Code tidak terdaftar");
            }

            RefAddr newRefAddr = new RefAddr()
            {
                RefAddrName = Req.RefAddrName,
                RefAddrCode = Req.RefAddrCode
            };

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

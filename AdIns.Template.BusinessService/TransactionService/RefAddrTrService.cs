using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.category;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.refaddr;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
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

        public RefAddrTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, IRefAddrTrObService iRefAddrTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRefAddrTrObService = iRefAddrTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddRefAddr(ReqAddRefAddrObj request)
        {
            ReqByCodeObj reqCode = new ReqByCodeObj()
            {
                code = request.AddrCode
            };

            RefAddr currentRefAddrCode = iRefAddrTrObService.GetRefAddrByCode(reqCode).Result;
            if (currentRefAddrCode != null)
            {

            }
            
            ReqByNameObj reqName = new ReqByNameObj()
            {
                name = request.AddrName
            };

            RefAddr currentRefAddrName = iRefAddrTrObService.GetRefAddrByName(reqName).Result;
            if (currentRefAddrName != null)
            {

            }
            RefAddr newRefAddr = new RefAddr()
            {
                AddrCode = request.AddrCode,
                AddrName = request.AddrName,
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
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.OfficeBankAcc;
using AdIns.Template.DTO.Response.RefPaymentAlloc;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RefPaymentAllocTrObService : BaseService, IRefPaymentAllocTrObService
    {
        private readonly TemplateContext context;

        public RefPaymentAllocTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<RefPaymentAlloc> GetRefPaymentAllocEntByRefPaymentAllocId(ReqByIdObj req)
        {
            RefPaymentAlloc all = await context.RefPaymentAlloc.Where(x => x.RefPaymentAllocId == req.Id).FirstOrDefaultAsync();
            return all;
        }

        public async Task<ResRefPaymentAllocObj> GetRefPaymentAllocObjByRefPaymentAllocId(ReqByIdObj req)
        {
            RefPaymentAlloc all = await GetRefPaymentAllocEntByRefPaymentAllocId(req);
            ResRefPaymentAllocObj res = new()
            {
                BaseCoa = all.BaseCoa ?? null,
                IsPaymentReceive = all.IsPaymentReceive.ToString(),
                IsPettyCash = all.IsPettyCash.ToString(),
                PaymentAllocationName = all.PaymentAllocationName,
                PaymentAllocCode = all.PaymentAllocCode,
                RefPaymentAllocId = all.RefPaymentAllocId,
                IsActive = all.IsActive.ToString()
            };
            return res;
        }
    }
}

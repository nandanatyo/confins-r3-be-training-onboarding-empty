using AdIns.Core.Service;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Response.PaymentAllocation;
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
    public class RefPaymentAllocationTrObService : BaseService, IRefPaymentAllocationTrObService
    {
        private readonly TemplateContext context;

        public RefPaymentAllocationTrObService(TemplateContext context, IHttpContextAccessor httpContextAccessor): base(httpContextAccessor)
        {
            this.context = context;
        }

        public async Task<RefPaymentAlloc> GetRefPaymentAllocEntById(ReqByIdObj reqByIdObj)
        {
            return await context.RefPaymentAlloc.Where(x => x.RefPaymentAllocId == reqByIdObj.Id).FirstOrDefaultAsync();
        }

        public async Task<ResEditRefPaymentAllocationObj> GetResEditRefPaymentAllocationObjById(ReqByIdObj reqByIdObj)
        {
            ResEditRefPaymentAllocationObj result = new ResEditRefPaymentAllocationObj();
            result = await context.RefPaymentAlloc
                                    .Where(x => x.RefPaymentAllocId == reqByIdObj.Id)
                                    .Select(x => new ResEditRefPaymentAllocationObj
                                    {
                                        PaymentAllocCode = x.PaymentAllocCode,
                                        PaymentAllocName = x.PaymentAllocName,
                                        BaseCoa = x.BaseCoa,
                                        IsPaymentReceive = x.IsPaymentReceive,
                                        IsPettyCash= x.IsPettyCash,
                                        IsActive = x.IsActive,
                                    })
                                    .FirstOrDefaultAsync();
            return result;
        }
    }
}

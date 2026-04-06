using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.PaymentAllocation;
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
    public class RefPaymentAllocationTrService: BaseService, IRefPaymentAllocationTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private IRefPaymentAllocationTrObService iRefPaymentAllocationTrObService;

        public RefPaymentAllocationTrService(TemplateContext context,
            Func<BaseDbContext, IRepository> repository,
            IRefPaymentAllocationTrObService refPaymentAllocationTrObService,
            IHttpContextAccessor httpContextAccessor): base(httpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRefPaymentAllocationTrObService = refPaymentAllocationTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<RefPaymentAlloc> AddEditPaymentAllocation(ReqAddEditPaymentAllocationObj request)
        {
            RefPaymentAlloc refPaymentAlloc;
            if(request.RefPaymentAllocId == null || request.RefPaymentAllocId == 0)
            {
                refPaymentAlloc = new RefPaymentAlloc()
                {
                    PaymentAllocCode = request.PaymentAllocCode,
                    PaymentAllocName = request.PaymentAllocName,
                    BaseCoa = request.BaseCoa,
                    IsPaymentReceive = request.IsPaymentReceive,
                    IsPettyCash = request.IsPettyCash,
                    IsActive = 'Y',
                };

                await repository.AddAsync(refPaymentAlloc);
            }
            else
            {
                ReqByIdObj req = new ReqByIdObj()
                {
                    Id = (long)request.RefPaymentAllocId
                };
                refPaymentAlloc = iRefPaymentAllocationTrObService.GetRefPaymentAllocEntById(req).Result;

                refPaymentAlloc.PaymentAllocCode = request.PaymentAllocCode;
                refPaymentAlloc.PaymentAllocName = request.PaymentAllocName;
                refPaymentAlloc.BaseCoa = request.BaseCoa;
                refPaymentAlloc.IsPaymentReceive = request.IsPaymentReceive;
                refPaymentAlloc.IsPettyCash = request.IsPettyCash;
                refPaymentAlloc.IsActive = request.IsActive;
            }
            try
            {
                await repository.SaveChangesAsync();
                return refPaymentAlloc;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }
    }
}

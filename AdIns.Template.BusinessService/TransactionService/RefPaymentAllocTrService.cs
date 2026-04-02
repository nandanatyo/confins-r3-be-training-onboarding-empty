using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Request.OfficeBankAcc;
using AdIns.Template.DTO.Request.RefPaymentAlloc;
using AdIns.Template.DTO.Response.OfficeBankAcc;
using AdIns.Template.DTO.Response.RefPaymentAlloc;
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
    public class RefPaymentAllocTrService : BaseService, IRefPaymentAllocTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IRefPaymentAllocTrObService refPaymentAllocTrObService;

        public RefPaymentAllocTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository,
            IHttpContextAccessor ContextAncessor, IRefPaymentAllocTrObService refPaymentAllocTrObService)
            : base(ContextAncessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.refPaymentAllocTrObService = refPaymentAllocTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResRefPaymentAllocObj> AddEditRefPaymentAlloc(ReqAddEditRefPaymentAllocObj req)
        {
            if (req == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_EMPTY, new[] { "Request" });
            }
            RefPaymentAlloc all = new();
            if (req.RefPaymentAllocId == null)
            {
                all = new()
                {
                    BaseCoa = string.IsNullOrWhiteSpace(req.BaseCoa) ? null : req.BaseCoa,
                    IsActive = 'Y',
                    PaymentAllocCode = req.PaymentAllocCode,
                    PaymentAllocationName = req.PaymentAllocationName,
                    IsPettyCash = req.IsPettyCash[0],
                    IsPaymentReceive = req.IsPaymentReceive[0],
                };
            }
            else
            {
                all = await refPaymentAllocTrObService.GetRefPaymentAllocEntByRefPaymentAllocId(new ReqByIdObj { Id = (long)req.RefPaymentAllocId });
                if (all == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Payment Allocation" });
                }
                all.IsPaymentReceive = req.IsPaymentReceive[0];
                all.PaymentAllocCode = req.PaymentAllocCode;
                all.IsPettyCash = req.IsPettyCash[0];
                all.PaymentAllocationName = req.PaymentAllocationName;
                all.IsActive = req.IsActive != null ? req.IsActive[0] : all.IsActive;
                all.BaseCoa = string.IsNullOrWhiteSpace(req.BaseCoa) ? null : req.BaseCoa;
            }
            try
            {
                if (req.RefPaymentAllocId == null) 
                    await repository.AddAsync(all);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
            return new ResRefPaymentAllocObj
            {
                BaseCoa = all.BaseCoa ?? "",
                IsPaymentReceive = all.IsPaymentReceive.ToString(),
                IsPettyCash = all.IsPettyCash.ToString(),
                PaymentAllocationName = all.PaymentAllocationName,
                PaymentAllocCode = all.PaymentAllocCode,
                RefPaymentAllocId = all.RefPaymentAllocId,
                IsActive = all.IsActive.ToString(),
            };
        }
    }
}

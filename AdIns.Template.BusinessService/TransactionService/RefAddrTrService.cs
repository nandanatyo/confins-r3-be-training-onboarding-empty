using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.RefAddr;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class RefAddrTrService : BaseService, IRefAddrTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IRefAddrTrObService refAddrTrObService;

        public RefAddrTrService(
            TemplateContext context,
            IHttpContextAccessor httpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IRefAddrTrObService refAddrTrObService
        ) : base(httpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.refAddrTrObService = refAddrTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddRefAddr(ReqAddRefAddrObj request)
        {
            var existing = await refAddrTrObService.GetByCode(request.RefAddrCode);

            if (existing != null)
            {
                throw new Exception("RefAddrCode already exists");
            }

            RefAddr newRefAddr = new RefAddr()
            {
                ReffAddrCode = request.RefAddrCode,
                ReffAddrName = request.RefAddrName
            };

            await repository.AddAsync(newRefAddr);
            await repository.SaveChangesAsync();
        }
    }
}
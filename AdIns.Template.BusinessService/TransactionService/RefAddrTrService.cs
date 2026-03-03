using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.General;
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
        private TemplateContext context;
        private IRepository repository;
        private readonly IRefAddrTrObService iRefAddrTrObService;

        public RefAddrTrService(
            TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IRefAddrTrObService iRefAddrTrObService
        ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRefAddrTrObService = iRefAddrTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddRefAddr(ReqAddrRefAddObj request)
        {
            ReqByNameObj req = new ReqByNameObj()
            {
                Name = request.RefAddrName
            };

            ReqByCodeObj req1 = new ReqByCodeObj()
            {
                Code = request.RefAddrCode
            };

            RefAddr currentRefAddr = await iRefAddrTrObService.GetRefAddrByName(req);
            if (currentRefAddr != null)
            {
                throw new Exception("RefAddr name already exists");
            }

            RefAddr currentRefAddr1 = await iRefAddrTrObService.GetRefAddrByCode(req1);
            if (currentRefAddr1 != null)
            {
                throw new Exception("RefAddr code already exists");
            }

            RefAddr newRefAddr = new RefAddr()
            {
                RefAddrName = request.RefAddrName,
                RefAddrCode = request.RefAddrCode
            };

            try
            {
                await repository.AddAsync(newRefAddr);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }

        public Task AddRefAdd(ReqAddrRefAddObj request)
        {
            throw new NotImplementedException();
        }
    }
}
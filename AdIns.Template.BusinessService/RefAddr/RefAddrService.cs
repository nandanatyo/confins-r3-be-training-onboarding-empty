using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.ref_addr;
using AdIns.Template.DTO.Response.ref_addr;
using AdIns.Template.Interface.Service;
using Decor;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class RefAddrTrService : BaseService, IRefAddrService
    {
        private TemplateContext context;
        private IRepository repository;

        public RefAddrTrService(
            TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository
        ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddAsync(ReqAddRefAddr request)
        {
            if (string.IsNullOrWhiteSpace(request.RefAddrCode))
                throw new Exception("RefAddrCode is required");

            if (string.IsNullOrWhiteSpace(request.RefAddrName))
                throw new Exception("RefAddrName is required");

            bool exists = context.RefAddr
                .Any(x => x.RefAddrCode == request.RefAddrCode);

            if (exists)
                throw new Exception("RefAddrCode already exists");

            RefAddr newEntity = new RefAddr()
            {
                RefAddrCode = request.RefAddrCode,
                RefAddrName = request.RefAddrName
            };

            try
            {
                await repository.AddAsync(newEntity);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.ToString());
            }
        }


        
    }
}
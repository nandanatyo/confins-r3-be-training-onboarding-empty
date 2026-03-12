using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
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
    public class RefAddressTrService : BaseService, IRefAddressTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IRefAddressTrObService iRefAddressTrObService;

        public RefAddressTrService(TemplateContext context, 
            Func<BaseDbContext, IRepository> repository, IRefAddressTrObService iRefAddressTrObService,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRefAddressTrObService = iRefAddressTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddRefAddress (ReqAddRefAddressObj request)
        {
            ReqByNameObj req = new ReqByNameObj()
            {
                Name = request.RefAddressName,
            };
            RefAddr currentRefAddr = iRefAddressTrObService.GetRefAddrByName(req).Result;
            if (currentRefAddr != null)
            {
                // THROW Error
                throw new Exception("Current ref address already exist");

            }
            RefAddr newRefAddr = new RefAddr()
            {
                RefAddrName = request.RefAddressName,
                RefAddrCode = request.RefAddressCode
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

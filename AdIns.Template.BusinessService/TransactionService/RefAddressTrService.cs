using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.category;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.refaddress;
using AdIns.Template.DTO.Response.category;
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
        private TemplateContext context;
        private IRepository repository;
        private readonly IRefAddressTrObService refAddressTrObService;


        public RefAddressTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext,
            IRepository> repository,
            IRefAddressTrObService iRefAddressObService)
            : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.refAddressTrObService = iRefAddressObService;
        }


        [Decorate(typeof(TransactionHandler))]
        //YG DIBAWAH INI GANTIIN MASI COPAS
        public async Task AddRefAddress(ReqAddRefAddressObj request)
        {
            ReqByCodeObj req = new ReqByCodeObj()
            {
                Code = request.RefAddrCode
            };

            RefAddr currentRefAddr = refAddressTrObService.GetRefAddrByCode(req).Result;

            if (currentRefAddr == null)
            {
                // THROW ERROR
            }



            RefAddr newRefAddr = new RefAddr()
            {
                ReffAddrCode = request.RefAddrCode,
                ReffAddrName = request.RefAddrName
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

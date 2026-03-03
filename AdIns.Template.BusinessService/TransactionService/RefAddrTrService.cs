using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.refaddr;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.RefAddr;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionObjectService;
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

        public RefAddrTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository, IRefAddrTrObService iRefAddrTrOrbService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRefAddrTrObService = iRefAddrTrOrbService;
        }

        [Decorate(typeof(TransactionHandler))]

        
        public async Task AddRefAddr(ReqAddRefAddrObj request)
        {
            
               
            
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
                throw new Exception(ex.InnerException.ToString());
            }
        }
    }
}

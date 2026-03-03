using System;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.DataAccess.Repository;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class RefAddrTrService : BaseService, IRefAddrTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly IRefAddrTrObjService iRefAddrTrObjService;

        public RefAddrTrService(TemplateContext _context, IHttpContextAccessor _iHttpContextAccessor,
            Func<BaseDbContext, IRepository> _repository, IRefAddrTrObjService _iRefAddrTrObjService) : base(_iHttpContextAccessor)
        {
            this.context = _context;
            this.repository = _repository(_context);
            this.iRefAddrTrObjService = _iRefAddrTrObjService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddRefAddr(ReqAddRefAddrObj request)
        {

            ReqByCodeObj mRequest = new ReqByCodeObj()
            {
                Code = request.AddrCode
            };

            RefAddr currRefAddr = iRefAddrTrObjService.GetRefAddrByCode(mRequest).Result;
            if (currRefAddr != null)
            {
                // Throw
            }

            RefAddr newRefAddr = new RefAddr()
            {
                AddrCode = request.AddrCode,
                AddrName = request.AddrName
            };

            try
            {
                await repository.AddAsync(newRefAddr);
                await repository.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.InnerException.ToString());
            }
        }
    }
}


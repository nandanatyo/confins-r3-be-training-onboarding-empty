using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.DataModel.Generic;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefAddr;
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
    public class RefAddrTrService : BaseService, IRefAddrTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly IRefAddrTrObService iRefAddrTrObService;
        public RefAddrTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IRefAddrTrObService iRefAddrTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRefAddrTrObService = iRefAddrTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddRefAddr(ReqAddRefAddrObj request)
        {
            ReqByNameObj req = new ReqByNameObj()
            {
                name = request.RefAddrName
            };

            RefAddr currentRefAddr = iRefAddrTrObService.GetRefAddrByName(req).Result;
            if (currentRefAddr == null) 
            {
                throw new Exception("Ref Address sudah terdaftar");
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
                throw new Exception(ex.InnerException.ToString());
            }
        }
        public async Task<List<KeyValueObj>> GetListKeyValueRefAddressKeyValue()

        {

            List<KeyValueObj> res = new List<KeyValueObj>();

            res = (from r in context.RefAddr

                   select new KeyValueObj

                   {

                       Key = r.RefAddrId,

                       Value = r.RefAddrName,

                   }).ToList();

            return res;

        }

    }
}

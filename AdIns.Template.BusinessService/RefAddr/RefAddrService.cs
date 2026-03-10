using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.DataModel.Generic;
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
        public async Task AddEditAsync(ReqAddRefAddr request)
        {
            RefAddr currentRefAddrByCode = context.RefAddr
                .FirstOrDefault(x => x.RefAddrCode == request.RefAddrCode);

            if (request.RefAddrId > 0)
            {
                RefAddr existingEntity = context.RefAddr
                    .FirstOrDefault(x => x.RefAddrId == request.RefAddrId);

                if (existingEntity == null)
                {
                    string[] err = { "RefAddrId " + request.RefAddrId };
                    throw new Exception($"Data Not Found: RefAddrId {request.RefAddrId}");
                }

                existingEntity.RefAddrCode = request.RefAddrCode;
                existingEntity.RefAddrName = request.Address;
            }
            else
            {
                if (currentRefAddrByCode != null)
                {
                    throw new Exception($"Duplicate Data: RefAddrCode {request.RefAddrCode} already exists.");
                }

                RefAddr newEntity = new RefAddr()
                {
                    RefAddrCode = request.RefAddrCode,
                    RefAddrName = request.Address
                };

                await repository.AddAsync(newEntity);
            }

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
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
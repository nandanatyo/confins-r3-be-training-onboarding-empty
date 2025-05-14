using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Reseller;
using AdIns.Template.DTO.Request.Wishlist;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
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
    public class ResellerTrService : BaseService, IResellerTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IResellerTrObService iResellerTrObService;
        private readonly IRefDocumentTrObService iRefDocumentTrObService;

        public ResellerTrService(TemplateContext context, IResellerTrObService iResellerTrObService, IRefDocumentTrObService iRefDocumentTrObService, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iResellerTrObService = iResellerTrObService;
            this.iRefDocumentTrObService = iRefDocumentTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddReseller(ReqAddResellerObj req)
        {
            ReqByIdObj reqById = new ReqByIdObj()
            {
                Id = req.CustId
            };

            Reseller currReseller = await context.Reseller
                                                  .Where(o => o.CustId == req.CustId)
                                                  .FirstOrDefaultAsync();

            bool isKtp = req.listValue.Any(x => x.RefDocumentId == 1);
            bool isKk = req.listValue.Any(x => x.RefDocumentId == 2);
            bool isSim = req.listValue.Any(x => x.RefDocumentId == 3);

            if (currReseller != null)
            {
                currReseller.IsKtp = isKtp;
                currReseller.IsKk = isKk;
                currReseller.IsSim = isSim;
            }
            else
            {
                Reseller newReseller = new Reseller()
                {
                    CustId = req.CustId,
                    IsKtp = isKtp,
                    IsKk = isKk,
                    IsSim = isSim,
                };

                await repository.AddAsync(newReseller);
            }

            await repository.SaveChangesAsync();
        }

    }
}

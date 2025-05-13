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

        public ResellerTrService(TemplateContext context, IResellerTrObService iResellerTrObService, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iResellerTrObService = iResellerTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddReseller(ReqAddResellerObj req)
        {
           
            ReqByIdObj reqById = new ReqByIdObj()
            {
                Id = req.CustId
            };

            Reseller currReseller = iResellerTrObService.GetResellerByCustId(reqById).Result;

            if (currReseller != null)
            {
                currReseller.IsKtp = req.IsKtp;
                currReseller.IsKk = req.IsKk;
                currReseller.IsSim = req.IsSim;
            }
            else
            {
                Reseller newReseller = new Reseller()
                {
                    CustId = req.CustId,
                    IsKtp = req.IsKtp,
                    IsKk = req.IsKk,
                    IsSim = req.IsSim,
                };

                await repository.AddAsync(newReseller);
            }

            await repository.SaveChangesAsync();
        }
    }
}

using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Reseller;
using AdIns.Template.DTO.Request.Wishlist;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Castle.Core.Resource;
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
        private readonly ICustTrObService icustTrObService;

        public ResellerTrService(TemplateContext context, IResellerTrObService iResellerTrObService, IRefDocumentTrObService iRefDocumentTrObService, ICustTrObService icustTrObService, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iResellerTrObService = iResellerTrObService;
            this.iRefDocumentTrObService = iRefDocumentTrObService;
            this.icustTrObService = icustTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddReseller(ReqAddResellerObj req)
        {
            ReqByIdNoObj reqByIdNo = new ReqByIdNoObj()
            {
                IdNo = req.IdNo,
            };

            Cust cust = await icustTrObService.GetCustByCustIdNo(reqByIdNo);

            if (cust == null)
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);

            foreach (ReqDocumentObj item in req.listValue)
            {
                Reseller newReseller = new Reseller()
                {
                    CustId = cust.CustId,
                    RefDocumentId = item.RefDocumentId
                };

                await context.Reseller.AddAsync(newReseller);
            }

            await repository.SaveChangesAsync();
        }

    }
}

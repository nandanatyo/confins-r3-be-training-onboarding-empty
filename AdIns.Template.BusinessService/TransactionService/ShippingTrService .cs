using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Shipping;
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
    public class ShippingTrService : BaseService, IShippingTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;

        public ShippingTrService(
            TemplateContext context,
            IHttpContextAccessor accessor,
            Func<BaseDbContext, IRepository> repository
        ) : base(accessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Shipping> AddShipping(ReqAddShippingObj req)
        {
            if (req == null)
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);

            // 1️⃣ Validate Order Exist
            OrderH order = await context.OrderHs
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.OrderHId == req.OrderHId);

            if (order == null)
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Order" });

            // 2️⃣ Validate Date
            if (req.ShippingDt < order.OrderDt)
                throw new AdInsCustomException("Shipping date cannot be earlier than order date");

            if (string.IsNullOrWhiteSpace(req.ReciverName))
                throw new AdInsCustomException("Receiver name required");

            if (string.IsNullOrWhiteSpace(req.ShippingStat))
                throw new AdInsCustomException("Shipping status required");

            Shipping shipping = new Shipping
            {
                OrderHId = req.OrderHId,
                ShippingDt = req.ShippingDt,
                ReciverName = req.ReciverName,
                ShippingStat = req.ShippingStat
            };

            await repository.AddAsync(shipping);
            await repository.SaveChangesAsync();

            return shipping;
        }
    }
}

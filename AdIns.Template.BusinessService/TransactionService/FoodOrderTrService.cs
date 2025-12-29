using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataAccess.Migrations;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.FoodOrder;
using AdIns.Template.DTO.Response.FoodOrder;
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
    public class FoodOrderTrService : BaseService, IFoodOrderTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;

        public FoodOrderTrService(
            TemplateContext context, IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResAddFoodOrderObj> AddFoodOrderAsync(ReqAddFoodOrderObj requestDto)
        {
            var food = await context.RefFood
            .FirstOrDefaultAsync(f => f.RefFoodId == requestDto.RefFoodId);

            if (food == null)
                throw new Exception("Food not found");

            var subtotal = food.RefFoodPrice * requestDto.Qty;
            var orderStatus = Common.CommonConstant.ORD_STAT_NEW;
            var now = DateTime.UtcNow;

            var order = new DataModel.Entities.FoodOrder
            {
                RefFoodId = requestDto.RefFoodId,
                Qty = requestDto.Qty,
                Status = orderStatus,
                IsPaid = false,
                Subtotal = subtotal,
                DtmCrt = now,
                DtmUpd = now,
                UsrCrt = "system",
                UsrUpd = "system"
            };

            context.FoodOrder.Add(order);
            await context.SaveChangesAsync();

            return new ResAddFoodOrderObj
            {
                FoodOrderId = order.FoodOrderId,
                RefFoodId = order.RefFoodId,
                Qty = order.Qty,
                Status = order.Status,
                IsPaid = order.IsPaid,
                Subtotal = order.Subtotal,
                DtmCrt = order.DtmCrt,
                DtmUpd = order.DtmUpd,
                UsrCrt = order.UsrCrt,
                UsrUpd = order.UsrUpd,
                FoodType = food.RefFoodType
            };

        }


        [Decorate(typeof(TransactionHandler))]
        public async Task<ResAddFoodOrderObj> UpdateOrderStatusAsync(long foodOrderId)
        {
            var order = await context.FoodOrder.FirstOrDefaultAsync(o => o.FoodOrderId == foodOrderId);
            if (order == null)
                throw new Exception("Order not found");

            var refFood = await context.RefFood.FirstOrDefaultAsync(f => f.RefFoodId == order.RefFoodId);
            if (refFood == null)
                throw new Exception("Related food item not found");

            // Update status berdasarkan FoodType
            if (refFood.RefFoodType.ToUpper() == "FOOD")
                order.Status = "OCP";
            else if (refFood.RefFoodType.ToUpper() == "DRINK")
                order.Status = "Done";
            else
                throw new Exception("Unknown food type");

            order.IsPaid = false;
            order.DtmUpd = DateTime.UtcNow;
            order.UsrUpd = "system";

            await context.SaveChangesAsync();

            return new ResAddFoodOrderObj
            {
                FoodOrderId = order.FoodOrderId,
                RefFoodId = order.RefFoodId,
                Qty = order.Qty,
                Status = order.Status,
                IsPaid = order.IsPaid,
                Subtotal = order.Subtotal,
                DtmCrt = order.DtmCrt,
                DtmUpd = order.DtmUpd,
                UsrCrt = order.UsrCrt,
                UsrUpd = order.UsrUpd
            };
        }


        [Decorate(typeof(TransactionHandler))]
        public async Task<ResAddFoodOrderObj> UpdateOrderStatusAsync(long foodOrderId, string statusName)
        {
            var order = await context.FoodOrder.FirstOrDefaultAsync(o => o.FoodOrderId == foodOrderId);
            if (order == null)
                throw new Exception("Order not found");


            order.Status = statusName;
            order.IsPaid = false;
            order.DtmUpd = DateTime.UtcNow;
            order.UsrUpd = "system";

            await context.SaveChangesAsync();

            return new ResAddFoodOrderObj
            {
                FoodOrderId = order.FoodOrderId,
                RefFoodId = order.RefFoodId,
                Qty = order.Qty,
                Status = order.Status,
                IsPaid = order.IsPaid,
                Subtotal = order.Subtotal,
                DtmCrt = order.DtmCrt,
                DtmUpd = order.DtmUpd,
                UsrCrt = order.UsrCrt,
                UsrUpd = order.UsrUpd
            };
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResAddFoodOrderObj> UpdateIsPaidAsync(long foodOrderId)
        {
            var order = await context.FoodOrder.FirstOrDefaultAsync(o => o.FoodOrderId == foodOrderId);
            if (order == null)
                throw new Exception("Order not found");


            order.IsPaid = true;
            order.DtmUpd = DateTime.UtcNow;
            order.UsrUpd = "system";

            await context.SaveChangesAsync();

            return new ResAddFoodOrderObj
            {
                FoodOrderId = order.FoodOrderId,
                RefFoodId = order.RefFoodId,
                Qty = order.Qty,
                Status = order.Status,
                IsPaid = order.IsPaid,
                Subtotal = order.Subtotal,
                DtmCrt = order.DtmCrt,
                DtmUpd = order.DtmUpd,
                UsrCrt = order.UsrCrt,
                UsrUpd = order.UsrUpd
            };
        }



    }
}

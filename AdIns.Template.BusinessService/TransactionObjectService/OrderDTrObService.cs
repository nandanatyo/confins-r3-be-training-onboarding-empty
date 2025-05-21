using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.OrderD;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.OrderD;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class OrderDTrObService : BaseService, IOrderDTrObService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;

        public OrderDTrObService(TemplateContext context, Func<BaseDbContext, IRepository> repository, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        public async Task<OrderD> GetOrder_DByOrder_DId(ReqByIdObj req)
        {
            OrderD orderD = context.OrderD.Where(x => x.OrderDId == req.Id).FirstOrDefaultAsync().Result;

            return orderD;
        }

        public async Task<ResListOrderDObj> GetListOrderDByCustId(ReqByIdObj req)
        {
            ResListOrderDObj res = new ResListOrderDObj();
            res.ListOrderDObj = await (from od in context.OrderD
                                       join oh in context.OrderH on od.OrderHId equals oh.OrderHId
                                       join c in context.Cust on oh.CustId equals c.CustId
                                       where c.CustId == req.Id
                                       select new OrderDObj
                                       {
                                           OrderDId = od.OrderDId,
                                           OrderHId = od.OrderHId,
                                           ProductId = od.ProductId,
                                           Qty = od.Qty,
                                           Subtotal = od.Subtotal,
                                           Notes = od.Notes,
                                       }).ToListAsync();

            return res;
        }


        public async Task<string> GenerateOrderNo()
        {
            try
            {
                string todayDate = DateTime.Now.ToString("yyMMdd");
                string orderPrefix = "ORD";

                var ms = await context.MasterSequence
                                      .Where(s => s.MasterSeqCode == "ORD")
                                      .FirstOrDefaultAsync();

                int nextSequenceNo;

                if (ms == null)
                {
                    nextSequenceNo = 1;
                    ms = new MasterSequence
                    {
                        SequenceName = orderPrefix,
                        SequenceNo = nextSequenceNo,
                        MasterSeqCode = "ORD",
                    };
                    await context.MasterSequence.AddAsync(ms);
                }
                else
                {
                    nextSequenceNo = ms.SequenceNo;
                }

                string OrderNo = $"{orderPrefix}{todayDate}{nextSequenceNo:D3}";

                ms.SequenceNo = ms.SequenceNo + 1;

                await repository.SaveChangesAsync();

                //Format: ORDyymmdd(001)
                return OrderNo;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in GenerateOrderNo: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        public async Task<ResGetOrderByOrderHId> GetOrderDetailsByOrderNo(ReqByCodeObj req)
        {
            ResGetOrderByOrderHId result = await (from oh in context.OrderH
                                                  join c in context.Cust on oh.CustId equals c.CustId
                                                  join od in context.OrderD on oh.OrderHId equals od.OrderHId
                                                  join p in context.Product on od.ProductId equals p.ProductId
                                                  where oh.OrderNo == req.Code
                                                  select new ResGetOrderByOrderHId
                                                  {
                                                      OrderNo = oh.OrderNo,
                                                      CustFullName = c.CustFullName,
                                                      ProductName = p.ProductName,
                                                      Price = p.Price,
                                                      Qty = od.Qty,
                                                  }).FirstOrDefaultAsync();
            return result;
        }

        public async Task<ResOrderFoodListObj> GetFoodItems(ReqOrderConsumablesListObj req)
        {
            ResOrderFoodListObj foodItems = new ResOrderFoodListObj
            {
                OrderedFood = new List<string>() 
            };

            foreach (ReqOrderConsumablesObj item in req.ConsumablesList)
            {
                if (item.IsFood == true)
                {
                    foodItems.OrderedFood.Add(item.ConsumablesName); 
                }
            }

            return foodItems;
        }


        public async Task<ResOrderDrinkListObj> GetDrinkItems(ReqOrderConsumablesListObj req)
        {
            ResOrderDrinkListObj foodItems = new ResOrderDrinkListObj
            {
                OrderedDrink = new List<string>()
            };

            foreach (ReqOrderConsumablesObj item in req.ConsumablesList)
            {
                if (item.IsFood == false)
                {
                    foodItems.OrderedDrink.Add(item.ConsumablesName);
                }
            }

            return foodItems;
        }

    }
}

//using AdIns.Core.Service;
//using AdIns.Core.Transaction;
//using AdIns.DataAccess;
//using AdIns.Template.DataAccess.Context;
//using AdIns.Template.DataModel.Entities;
//using AdIns.Template.DTO.Request.Reservation;
//using AdIns.Template.Interface.TransactionObjectService;
//using AdIns.Template.Interface.TransactionService;
//using Decor;
//using Microsoft.AspNetCore.Http;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace AdIns.Template.BusinessService.TransactionService
//{
//    public class ReservationTrService : BaseService, IReservationTrService
//    {
//        private TemplateContext context;
//        private readonly IRepository repository;
//        IRoomTrObService iRoomTrObService;
//        IGuestTrObService iGuestTrObService;
//        public ReservationTrService(
//            TemplateContext context, IHttpContextAccessor iHttpContextAccessor,
//            Func<BaseDbContext, IRepository> repository,
//            IRoomTrObService iRoomTrObService, 
//            IGuestTrObService iGuestTrObService
//            ) : base(iHttpContextAccessor)
//        {
//            this.context = context;
//            this.repository = repository(context);
//            this.iGuestTrObService = iGuestTrObService;
//            this.iRoomTrObService = iRoomTrObService;
//        }

//        [Decorate(typeof(TransactionHandler))]
//        public async Task<Reservation> AddReservationAndRS(ReqAddReservationAndRSObj req)
//        {
//            f(req == null || req.ListAddRoomServiceObj == null || !req.ListAddOrderDObj.Any())
//            {
//                //throw
//            }

//            if (string.IsNullOrWhiteSpace(req.IdNo))
//            {
//                //throw
//            }
//            ReqByCodeObj reqByCodeObj = new ReqByCodeObj()
//            {
//                code = req.IdNo
//            };
//            Cust customer = iCustTrObService.GetCustByIdNo(reqByCodeObj).Result;
//            if (customer == null)
//            {
//                //throw
//            }

//            OrderH newOrderH = new OrderH()
//            {
//                OrderNo = GenerateOrderNo().Result,
//                OrderDT = req.OrderDt == DateTime.MinValue ? DateTime.Now : req.OrderDt,
//                TotalAmount = 0,
//                //OrderStat = CommonConstant.ORDER_STAT_NEW,
//                //Notes = req.Notes,
//            };

//            decimal totalAmount = 0;
//            foreach (ReqAddOrderDObj orderDObj in req.ListAddOrderDObj)
//            {
//                if (string.IsNullOrWhiteSpace(orderDObj.ProductCode))
//                {
//                    //throw
//                }
//                if (orderDObj.Qty <= 0)
//                {
//                    //throw error
//                }

//                //check product
//                ReqByCodeObj reqProductByCode = new ReqByCodeObj()
//                {
//                    code = orderDObj.ProductCode
//                };

//                Product product = iProductTrObService.GetProductByCode(reqByCodeObj).Result;
//                if (product == null)
//                {
//                    //throw error
//                }
//                decimal subTotal = orderDObj.Qty * product.Price;
//                totalAmount += subTotal;
//                OrderD newOrderD = new OrderD()
//                {
//                    ProductID = product.ProductId,
//                    Qty = orderDObj.Qty,
//                    Subtotal = subTotal,
//                    OrderHID = newOrderH.OrderHId
//                };
//                await repository.AddAsync(newOrderD);
//            }

//            newOrderH.TotalAmount = totalAmount;
//            await repository.SaveChangesAsync();
//            return newOrderH;
//        }


//    }
//}

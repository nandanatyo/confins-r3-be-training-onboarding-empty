using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.OrderD;
using AdIns.Template.DTO.Request.OrderH;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Http;

namespace AdIns.Template.BusinessService.TransactionService
{
	public class OrderHTrService: BaseService, IOrderHTrService
	{
		private readonly TemplateContext context;
		private readonly IRepository repository;
		private readonly IOrderHTrObjService iOrderHTrObjService;
		private readonly IProductTrObjService iProductTrObjService;

		public OrderHTrService(TemplateContext _context, IHttpContextAccessor _iHttpContextAccessor, Func<BaseDbContext, IRepository> _repository, IOrderHTrObjService _iOrderHTrObjService, IProductTrObjService _iProductTrObjService): base(_iHttpContextAccessor)
		{
			this.context = _context;
			this.repository = _repository(context);
			this.iOrderHTrObjService = _iOrderHTrObjService;
            this.iProductTrObjService = _iProductTrObjService;
        }

        public async Task<OrderH> AddOrderHAndOrderD(ReqAddOrderHAndListOrderDObj request)
		{
			OrderH newOrder = new OrderH()
			{
				CustId = request.CustomerID,
				TotalAmount = request.TotalAmount,
				OrderDt = request.OrderDt,
				OrderNo = "ORDER10001"
			};

			// Validasi product
			List<ReqOrderDObj> requestList = request.ListOrderD.ListOrderD;

			foreach (ReqOrderDObj list in requestList)
			{
				ReqByIdObj reqByIdObj = new ReqByIdObj()
				{
					Id = list.ProductId
				};

                Product existingProduct = iProductTrObjService.GetProductById(reqByIdObj).Result;
				if (existingProduct == null)
				{
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
                } else
				{
					try
					{
                        OrderD newOrderD = new OrderD()
                        {
                            ProductId = list.ProductId,
                            Qty = list.Qty,
                            Subtotal = list.Subtotal,
                            Notes = list.Notes
                        };
                        newOrder.OrderDetail.Add(newOrderD);
                    } catch (Exception e)
					{
                        throw new Exception(e.InnerException.Message ?? e.Message);
                    }
                }
            }

			try
			{
				await repository.AddAsync(newOrder);
				await repository.SaveChangesAsync();
				return newOrder;
			} catch (Exception e)
			{
                throw new Exception(e.InnerException.Message ?? e.Message);
            }
        }

        // Generate Order Number
        public async Task<string> GenerateOrderNo()
        {
            string todayDate = DateTime.Now.ToString("yyMMdd");
            string orderPrefix = "ORD";

            MasterSequence ms = await context.MasterSequence.Where(a => a.MasterSeqCode == orderPrefix).FirstOrDefaultAsync();
            int nextSequenceNo;
            if (ms == null)
            {
                // insert
                nextSequenceNo = 1;
                ms = new MasterSequence
                {
                    SequenceName = orderPrefix,
                    SeqNo = nextSequenceNo,
                    MasterSeqCode = orderPrefix
                };
            }
            else
            {
                // update
                nextSequenceNo = (int) ms.SeqNo;
            }
            string OrderNo = $"{orderPrefix}{todayDate}{nextSequenceNo:D3}";
            ms.SeqNo = ms.SeqNo + 1;
            await repository.SaveChangesAsync();
            return OrderNo;
        }
    }
}


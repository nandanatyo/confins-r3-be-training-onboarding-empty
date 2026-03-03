using System;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.OrderD;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
	public class OrderDTrObjService: BaseService, IOrderDTrObjService
	{
		private readonly TemplateContext context;

		public OrderDTrObjService (TemplateContext _context, IHttpContextAccessor _iHttpContextAccessor): base(_iHttpContextAccessor)
		{
			this.context = _context;
		}

        public async Task<OrderD> GetOrderDByProductId(ReqByIdObj request)
		{
			OrderD orderD = context.OrderD.Where(a => a.ProductId == request.Id).FirstOrDefaultAsync().Result;
			return orderD;
		}

		public async Task<ResOrderDListObj> GetListOrderDByCustomerId(ReqByIdObj request)
		{
            OrderH order = context.OrderH.Where(a => a.OrderHId == request.Id).AsNoTracking().FirstOrDefaultAsync().Result;
            if (order == null || order.OrderHId == null)
            {
                throw new Exception("Order is not available");
            }

            ResOrderDListObj response = new ResOrderDListObj();
            response.listOrderD = (from a in context.OrderD.Where(a => a.OrderHId == order.OrderHId)
                                    select new ResOrderDObj
                                    {
                                        OrderHId = a.OrderHId,
                                        ProductId = a.ProductId,
                                        Qty = a.Qty,
                                        Subtotal = a.Subtotal,
                                        Notes = a.Notes
                                    }).ToList();

            return response;
        }
    }
}
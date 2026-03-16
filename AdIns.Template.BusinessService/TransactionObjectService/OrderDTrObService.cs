using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.OrderD;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class OrderDTrObService : BaseService, IOrderDTrObService
    {
        private readonly TemplateContext context;

        public OrderDTrObService(
            TemplateContext context,
            IHttpContextAccessor accessor
        ) : base(accessor)
        {
            this.context = context;
        }

        public async Task<ResListOrderDObj> GetOrderDetailsByOrderNo(ReqByCodeObj req)
        {
            ResListOrderDObj res = new ResListOrderDObj();

            var header = await (
                from oh in context.OrderHs
                join c in context.Cust on oh.CustId equals c.CustId
                where oh.OrderNo == req.Code
                select new
                {
                    oh.OrderDt,
                    c.CustFullName,
                    c.IdNo
                }
            ).FirstOrDefaultAsync();

            if (header != null)
            {
                res.OrderDt = header.OrderDt;
                res.CustFullName = header.CustFullName;
                res.IdNo = header.IdNo;
                res.OrderNo = req.Code;
            }

            res.ListOrderD = await (
                from od in context.OrderDs
                join oh in context.OrderHs on od.OrderHId equals oh.OrderHId
                join p in context.Product on od.ProductId equals p.ProductId
                where oh.OrderNo == req.Code
                select new OrderDObj
                {
                    OrderDId = od.OrderDId,
                    OrderHId = od.OrderHId,
                    ProductId = od.ProductId,
                    ProductName = p.ProductName,
                    Price = p.Price,
                    Qty = od.Qty,
                    Subtotal = od.Subtotal,
                    Notes = od.Notes
                }
            ).ToListAsync();

            return res;
        }
    }
}
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.OrderD;
using AdIns.Template.DTO.Response.OrderH;
using AdIns.Template.DTO.Response.RefAddr;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class OrderHTrObService : BaseService, IOrderHTrObService
    {
        private readonly TemplateContext context;
        public OrderHTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResOrderHObj> GetOrderHById(ReqByIdObj req)
        {
            OrderH orderH = context.OrderH.Where(x => x.OrderHId == req.id).AsNoTracking().FirstOrDefaultAsync().Result;
            Cust c = context.Cust.Where(x => x.CustId == orderH.CustId).AsNoTracking().FirstOrDefaultAsync().Result;

            ResOrderHObj res = new ResOrderHObj();
            res.OrderHId = orderH.OrderHId;
            res.CustId = orderH.CustId;
            res.CustName = c.FullName;
            res.OrderNo = orderH.OrderNo;
            res.OrderDate = orderH.OrderDate;
            res.TotalAmout = orderH.TotalAmout;
            return res;
        }

        public async Task<ResOrderHListObj> GetAllOrderH()
        {
            ResOrderHListObj res = new ResOrderHListObj();

            res.ListOrderHObj = (from c in context.OrderH
                                  select new ResOrderHObj
                                  {
                                      OrderHId = c.OrderHId,
                                      CustId = c.CustId,
                                      OrderNo = c.OrderNo,
                                      TotalAmout = c.TotalAmout,
                                  }).ToList();
            return res;
        }

        public async Task<string> GenerateOrderNo()
        {
            MasterSequence masterSequence = context.MasterSequence.Where(x => x.SequenceName == "ORD").FirstOrDefaultAsync().Result;
            masterSequence.SeqNo += 1;

            string prefix = "ORD";
            string datePart = DateTime.Now.ToString("yyMMdd");
            string postfix = masterSequence.SeqNo.ToString("D3");

            return (prefix + datePart + postfix);
        }

        public async Task<ResListOrderDObj> GetOrderDetailsByOrderNo(ReqByCodeObj req)
        {
            ResListOrderDObj res = new ResListOrderDObj();
            res.ListOrderDOBJ = await (from od in context.OrderD
                                       join oh in context.OrderH on od.OrderHId equals oh.OrderHId
                                       join c in context.Cust on oh.CustId equals c.CustId
                                       join p in context.Products on od.ProductId equals p.ProductID
                                       where oh.OrderNo == req.orderNo
                                       select new OrderDObj
                                       {
                                           OrderDId = od.OrderDId,
                                           OrderHId = od.OrderHId,
                                           ProductName = p.ProductName,
                                           Qty = od.Qty,
                                           Subtotal = od.SubTotal,
                                           Notes = od.Notes,
                                       }).ToListAsync();

            return res;
        }
    }
}

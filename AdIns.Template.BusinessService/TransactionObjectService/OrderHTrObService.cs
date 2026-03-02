using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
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

            ResOrderHObj res = new ResOrderHObj();
            res.OrderHId = orderH.OrderHId;
            res.CustId = orderH.CustId;
            res.OrderNo = orderH.OrderNo;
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
    }
}

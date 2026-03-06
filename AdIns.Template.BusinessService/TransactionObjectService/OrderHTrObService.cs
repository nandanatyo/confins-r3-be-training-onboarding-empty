//using AdIns.Core.Service;
//using AdIns.Template.DataAccess.Context;
//using AdIns.Template.DataModel.Entities;
//using AdIns.Template.DTO.Request.General;
//using AdIns.Template.DTO.Response.OrderH;
//using AdIns.Template.Interface.TransactionObjectService;
//using Microsoft.AspNetCore.Http;
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace AdIns.Template.BusinessService.TransactionObjectService
//{
//    public class OrderHTrObService : BaseService, IOrderHTrObService
//    {
//        private readonly TemplateContext context;
//        public OrderHTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAssesor) : base(iHttpContextAssesor)
//        {
//            this.context = context;
//        }

//        public async Task<OrderH> GetOrderHByOrderNo(ReqByCodeObj req)
//        {
//            OrderH orderH = await context.OrderH.Where(x => x.OrderNo == req.code)
//                .FirstOrDefaultAsync();

//            return orderH;
//        }
//    }
//}

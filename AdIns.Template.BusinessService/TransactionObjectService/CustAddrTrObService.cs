using AdIns.Core.Service;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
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
    public class CustAddrTrObService : BaseService, ICustAddrTrObService
    {
        private readonly TemplateContext context;

        public CustAddrTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor) 
        {
            this.context = context;
        }

        public async Task<CustAddr> GetCustAddrByCustAddrId(ReqByIdObj req)
        {
            CustAddr result = await context.CustAddr.Where(x => x.CustAddrId == req.Id).FirstOrDefaultAsync();
            if(result == null)
            {
                throw new AdInsCustomException(ExceptionConstant.CUST_ADDR_EMPTY);
            }
            return result;
        }
    }
}

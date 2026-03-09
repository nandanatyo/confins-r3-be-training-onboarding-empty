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
    public class CustTrObService : BaseService, ICustTrObService
    {
        private readonly TemplateContext context;
        public CustTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<Cust> GetCustByCustFullName(ReqByCodeObj req)
        {

            Cust cust = context.Cust.Where(x => x.CustFullName == req.Code).FirstOrDefaultAsync().Result;
            if (cust == null)
            {
                throw new AdInsCustomException(ExceptionConstant.CUSTOMER_NOT_FOUND);
            }
            return cust;
        }
    }
}

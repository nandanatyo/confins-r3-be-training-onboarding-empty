using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using Google.Api;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public class CustTrobService : BaseService, ICustTrobService
    {
        private readonly TemplateContext context;

        public CustTrobService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor) : base
            (iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<Cust> GetCustByFullName(ReqByNameObj req)
        {
            Cust cust = context.Cust.Where (x=> x.CustFullName == req.Name)
                .FirstOrDefaultAsync().Result;
            return cust;
        }
        public async Task<Cust> GetCustByIdNo(ReqByCodeObj req)
        {
            Cust cust = context.Cust.Where(x => x.CustFullName == req.Code)
                .FirstOrDefaultAsync().Result;
            return cust;
        }

    }
}

using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Cust;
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
        public CustTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<Cust> GetCustByFullName(ReqByNameObj req)
        {
            Cust cust = context.Cust
                .Where(x => x.CustFullName == req.Name)
                .FirstOrDefaultAsync().Result;
            return cust != null ? cust : null; 
        }

        public Task<ResCustDataObj> GetCustData(ReqByIdObj req)
        {
            throw new NotImplementedException();
        }
    }
}

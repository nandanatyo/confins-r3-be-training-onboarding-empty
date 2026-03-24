using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Response.Reference;
using AdIns.Template.DTO.Response.TaxScheme;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RefTaxSchemeTrObService : BaseService, IRefTaxSchemeTrObService
    {
        private readonly TemplateContext context;
        public RefTaxSchemeTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListTaxSchemeObj> GetTaxSchemeByStatus(ReqContractStatusObj req)
        {
            ResListTaxSchemeObj res = new ResListTaxSchemeObj();

            res.ListTaxScheme = await (from t in context.RefTaxScheme
                                       where t.ContractStatus == req.Status
                                       select new ResTaxSchemeObj
                                       {
                                           RefTaxSchemeId = t.RefTaxSchemeId,
                                           ItemKey = t.ItemKey,
                                           ItemDesc = t.ItemDesc,
                                           ContractStatus = t.ContractStatus
                                       }).ToListAsync();

            return res;
        }
    }
}

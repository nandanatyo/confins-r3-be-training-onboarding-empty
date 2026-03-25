using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Res.RefTaxScheme;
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
    public class RefTaxSchemeTrObService : BaseService, IRefTaxSchemeTrObService
    {
        private readonly TemplateContext context;

        public RefTaxSchemeTrObService(TemplateContext context, IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListRefTaxSchemeObj> GetRefTaxSchemeByContractStatus(ReqByStatusObj req)
        {
            ResListRefTaxSchemeObj res = new ResListRefTaxSchemeObj();

            res.ListRefTaxScheme = await context.RefTaxScheme
                .Where(x => x.ContractStatus == req.Status)
                .Select(x => new ResRefTaxSchemeObj
                {
                    RefTaxSchemeId = x.RefTaxSchemeId,
                    ContractStatus = x.ContractStatus,
                    ItemDesc = x.ItemDesc,
                    ItemKey = x.ItemKey
                })
                .AsNoTracking()
                .ToListAsync();

            return res;
        }

        public async Task<ResListContractStatusObj> GetAllContractStatus()
        {
            ResListContractStatusObj res = new ResListContractStatusObj();

            res.ListContractStatusObj = await context.RefTaxScheme
                .Select(x => x.ContractStatus)
                .Distinct()
                .Select(x => new ResContractStatusObj
                {
                    ContractStatus = x
                })
                .AsNoTracking()
                .ToListAsync();

            return res;
        }
    }
}


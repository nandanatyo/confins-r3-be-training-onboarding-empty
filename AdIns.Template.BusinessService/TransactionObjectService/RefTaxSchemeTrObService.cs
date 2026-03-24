using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.RefTaxScheme;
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

        public RefTaxSchemeTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<RefTaxScheme> GetRefTaxSchemeById(ReqByIdObj req)
        {
            RefTaxScheme refTaxScheme = context.RefTaxScheme.Where(x => x.RefTaxSchemeId == req.Id).FirstOrDefaultAsync().Result;
            return refTaxScheme;
        }

        public async Task<List<RefTaxScheme>> GetListRefTaxSchemeByName(ReqByNameObj req)
        {
            List<RefTaxScheme> refTaxScheme = context.RefTaxScheme.Where(x => x.ContractStatus == req.Name).ToListAsync().Result;
            return refTaxScheme;
        }

        public async Task<ResListContractStatusObj> GetAllContractStatus()
        {
            ResListContractStatusObj res = new ResListContractStatusObj();

            res.ListContractStatus = await context.RefTaxScheme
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

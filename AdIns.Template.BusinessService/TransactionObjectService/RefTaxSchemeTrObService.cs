using AdIns.Core.Service;
using AdIns.Foundation.DTO.CustomObj.RefTaxOffice;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.CustomObj;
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

        public async Task<ResListRefTaxSchemeObj> GetAllRefTaxScheme()
        {
            ResListRefTaxSchemeObj res = new()
            {
                ListRefTaxScheme = (from r in context.RefTaxScheme
                                    select new RefTaxSchemeObj
                                    {
                                        RefTaxSchemeId = r.RefTaxSchemeId,
                                        ContractStatus = r.ContractStatus,
                                        ItemDesc = r.ItemDesc,
                                        ItemKey = r.ItemKey,
                                    }).AsNoTracking().ToList()
            };

            return await Task.FromResult(res);
        }

        public async Task<ResRefTaxSchemeObj> GetRefTaxSchemeByStatus(ReqByCodeObj req)
        {
            RefTaxScheme refTaxScheme = await context.RefTaxScheme.Where(x => x.ContractStatus == req.Code)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (refTaxScheme == null)
            {
                return null;
            }

            ResRefTaxSchemeObj res = new()
            {
                RefTaxSchemeId = refTaxScheme.RefTaxSchemeId,
                ContractStatus = refTaxScheme.ContractStatus,
                ItemDesc = refTaxScheme.ItemDesc,
                ItemKey = refTaxScheme.ItemKey,
            };

            return res;
        }

        public async Task<ResRefTaxSchemeObj> GetRefTaxSchemeByTaxSchemeId(ReqByIdObj req)
        {
            RefTaxScheme refTaxScheme = await context.RefTaxScheme.Where(x => x.RefTaxSchemeId == req.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (refTaxScheme == null)
            {
                return null;
            }

            ResRefTaxSchemeObj res = new()
            {
                RefTaxSchemeId = refTaxScheme.RefTaxSchemeId,
                ContractStatus = refTaxScheme.ContractStatus,
                ItemDesc = refTaxScheme.ItemDesc,
                ItemKey = refTaxScheme.ItemKey,
            };

            return res;
        }

        public async Task<List<RefTaxSchemeObj>> GetRefTaxSchemesByStatus(ReqByCodeObj req)
        {
            List<RefTaxSchemeObj> listRefTaxSchemes = (from r in context.RefTaxScheme
                                                       where r.ContractStatus == req.Code
                                                       select new RefTaxSchemeObj
                                                       {
                                                           RefTaxSchemeId= r.RefTaxSchemeId,
                                                           ContractStatus = r.ContractStatus,
                                                           ItemDesc = r.ItemDesc,
                                                           ItemKey = r.ItemKey,
                                                       }).AsNoTracking().ToList();

            return await Task.FromResult(listRefTaxSchemes);

        }
    }
}

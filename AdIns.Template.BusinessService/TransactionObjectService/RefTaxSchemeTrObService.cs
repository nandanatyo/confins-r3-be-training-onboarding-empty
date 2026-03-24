using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.RefTaxScheme;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Ocsp;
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

        public RefTaxSchemeTrObService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListRefTaxSchemeObj> GetAllRefTaxScheme()
        {
            ResListRefTaxSchemeObj res = new ResListRefTaxSchemeObj();

            res.RefTaxSchemeObjList = await(
                from rts in context.RefTaxScheme
                select new ResRefTaxSchemeObj
                {
                    RefTaxSchemeId = rts.RefTaxSchemeId,
                    ContractStatus = rts.ContractStatus,
                    ItemDesc = rts.ItemDesc,
                    ItemKey = rts.ItemKey
                }).ToListAsync();

            return res;
        }

        public async Task<ResListRefTaxSchemeObj> GetRefTaxSchemeByContractStatus(ReqByNameObj req)
        {
            ResListRefTaxSchemeObj res = new ResListRefTaxSchemeObj();

            res.RefTaxSchemeObjList = await (
                from rts in context.RefTaxScheme
                where rts.ContractStatus == req.Name
                select new ResRefTaxSchemeObj
                {
                    RefTaxSchemeId = rts.RefTaxSchemeId,
                    ContractStatus = rts.ContractStatus,
                    ItemDesc = rts.ItemDesc,
                    ItemKey = rts.ItemKey
                }).ToListAsync();

            return res;
        }
    }
}

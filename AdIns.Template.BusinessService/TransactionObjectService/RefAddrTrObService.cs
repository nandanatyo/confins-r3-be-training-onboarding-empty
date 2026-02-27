using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.RefAddr;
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
    public class RefAddrTrObService : BaseService, IRefAddrTrObService
    {
        private readonly TemplateContext context;
        public RefAddrTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAssesor) : base(iHttpContextAssesor)
        {
            this.context = context;
        }
        public async Task<ResRefAddrObj> GetRefAddrById(ReqByIdObj req)
        {
            RefAddr refaddr = context.RefAddr.Where(x => x.RefAddrId == req.Id)
                .AsNoTracking().FirstOrDefaultAsync().Result;

            ResRefAddrObj res = new ResRefAddrObj();
            res.RefAddrId = refaddr.RefAddrId;
            res.RefAddrName = refaddr.RefAddrName;
            res.RefAddrCode = refaddr.RefAddrCode;
            return res;
        }

        public async Task<RefAddr> GetRefAddrByName(ReqByNameObj req)
        {
            RefAddr refaddr= context.RefAddr.Where(x => x.RefAddrName== req.name)
                .FirstOrDefaultAsync().Result;

            return refaddr;
        }

        public async Task<RefAddr> GetRefAddrByCode(ReqByCodeObj req)
        {
            RefAddr refaddr = context.RefAddr.Where(x => x.RefAddrCode == req.code)
                .FirstOrDefaultAsync().Result;

            return refaddr;
        }

        public async Task<ResCategoryListObj> GetAllCategories()
        {
            ResCategoryListObj res = new ResCategoryListObj();

            res.ListCategoryObj = (

                from c in context.Category
                select new ResCategoryObj
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    IsParent = c.IsParent,
                    ParentId = c.ParentId
                }).ToList();
            return res;
        }
    }
}

using AdIns.Core.Service;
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
    public class RefZipCodeTrObService : BaseService, IRefZipCodeTrObService
    {
        private readonly TemplateContext context;
        public RefZipCodeTrObService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<RefZipCode> GetZipCodeByRefZipCodeId(ReqByIdObj request)
        {
            RefZipCode zipCode = await context.RefZipCode
                .Where(x => x.RefZipCodeId == request.Id)
                .FirstOrDefaultAsync();

            return zipCode;
        }
    }
}

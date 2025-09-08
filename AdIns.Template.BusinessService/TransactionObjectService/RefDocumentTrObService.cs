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
    public class RefDocumentTrObService : BaseService, IRefDocumentTrObService
    {
        private readonly TemplateContext context;

        public RefDocumentTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<RefDocument> GetRefDocumentByRefDocumentId(ReqByIdObj req)
        {
            RefDocument refDocument = context.RefDocument.Where(x => x.RefDocumentId == req.Id).FirstOrDefaultAsync().Result;
            return refDocument;
        }
    }
}

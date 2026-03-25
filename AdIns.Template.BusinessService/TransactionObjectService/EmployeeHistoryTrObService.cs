using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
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
    public class EmployeeHistoryTrObService : BaseService, IEmployeeHistoryTrObService
    {
        private readonly TemplateContext context;

        public EmployeeHistoryTrObService(TemplateContext context, IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            this.context = context;
        }

        public async Task<int?> GetLastUpdateSeq(ReqByIdObj req)
        {
            return await context.EmployeeHistory
                .Where(x => x.EmployeeId == req.Id)
                .OrderByDescending(x => x.UpdateSeq)
                .Select(x => (int) x.UpdateSeq)
                .FirstOrDefaultAsync();
        }
    }
}

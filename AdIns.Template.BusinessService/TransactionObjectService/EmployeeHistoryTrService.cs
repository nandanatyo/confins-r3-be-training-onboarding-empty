using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.Interface.TransactionService;
using AdIns.Template.Interface.TransactionObjectService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Decor;
using AdIns.Core.Transaction;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DataModel.Entities;
using Microsoft.EntityFrameworkCore;
using AdIns.Template.DTO.Request.EmployeeFamily;
using AdIns.Template.DTO.Request.EmployeeHistory;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class EmployeeHistoryTrService : BaseService, IEmployeeHistoryTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;

        public EmployeeHistoryTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository,
            IHttpContextAccessor ContextAncessor)
            : base(ContextAncessor)
        {
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddHistory(AddHistoryObj req)
        {
            int lastSeq = await context.EmployeeHistory.Where(x => x.EmployeeCode == req.EmployeeCode)
                .AsNoTracking().MaxAsync(x => (int?)x.UpdateSeq) ?? 0;
            EmployeeHistory history = new()
            {
                EmployeeName = req.EmployeeName,
                AssignedStatus = req.AssignedStatus,
                ContractStatus = req.ContractStatus,
                EmployeeAddress = req.EmployeeAddress,
                EmployeeCode = req.EmployeeCode,
                EmployeePhoneNumber = req.PhoneNumber,
                EmployeeStatus = req.EmployeeStatus,
                Gender = req.Gender[0],
                IsMarried = req.IsMarried,
                JoinDt = req.JoinDate,
                KtpNo = req.KtpNumber,
                RefZipcodeId = req.ZipcodeId,
            };
        }
    }
}

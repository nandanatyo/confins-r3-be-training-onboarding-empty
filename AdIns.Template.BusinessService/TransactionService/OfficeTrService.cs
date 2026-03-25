using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Req.Office;
using AdIns.Template.DTO.Res.Employee;
using AdIns.Template.DTO.Res.Office;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class OfficeTrService : BaseService, IOfficeTrService
    {
        private readonly IRepository repository;
        private readonly TemplateContext context;

        public OfficeTrService(
            TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository
        ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResOfficeObj> AddOfficeAndEmployees(ReqAddOfficeAndEmployeesObj req)
        {
            // ✅ STEP 1: Create ENTITY (not DTO)
            Office newOffice = new Office()
            {
                OfficeCode = await GenerateOfficeCode(),
                OfficeName = req.OfficeName,
                OfficeAddress = req.OfficeAddress,
                MainBranch = req.MainBranch,
                IsActive = req.IsActive,
                OfficeParentId = req.OfficeParentId,
                OfficePhoneNumber = req.OfficePhoneNumber,
                RefZipcodeId = req.RefZipcodeId
            };

            await repository.AddAsync(newOffice);
            await repository.SaveChangesAsync();

            // ✅ STEP 2: Handle employees
            var employeeIds = req.ListEmployeeObj.Select(x => x.EmployeeId).ToList();

            var employees = await context.Employee
                .Where(x => employeeIds.Contains(x.EmployeeId))
                .ToListAsync();

            foreach (var e in employees)
            {
                if (e.EmployeeStatus != "Active")
                    throw new Exception($"Employee {e.EmployeeId} is not active");

                if (e.OfficeId != null)
                    throw new Exception($"Employee {e.EmployeeCode} already assigned");

                e.OfficeId = newOffice.OfficeId;
                e.AssignedStatus = "Assigned";
            }

            await repository.SaveChangesAsync();

            // ✅ STEP 3: Return DTO (NOT entity)
            return new ResOfficeObj
            {
                OfficeId = newOffice.OfficeId,
                OfficeCode = newOffice.OfficeCode,
                OfficeName = newOffice.OfficeName,
                OfficeAddress = newOffice.OfficeAddress,
                MainBranch = newOffice.MainBranch,
                IsActive = newOffice.IsActive,
                OfficeParentId = newOffice.OfficeParentId.Value,
                OfficePhoneNumber = newOffice.OfficePhoneNumber,
                RefZipcodeId = newOffice.RefZipcodeId,
                Employees = employees.Select(e => new ResEmployeeObj
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = e.EmployeeName
                }).ToList()
            };
        }

        public async Task<string> GenerateOfficeCode()
        {
            string prefix = "OFF";
            string datePart = DateTime.Now.ToString("yyMMdd");
            string seqCode = "OFFICE";

            var seq = await context.MasterSequence
                .FirstOrDefaultAsync(x => x.MasterSeqCode == seqCode);

            if (seq == null)
            {
                seq = new MasterSequence
                {
                    MasterSeqCode = seqCode,
                    SequenceName = "Office Sequence",
                    SeqNo = 1
                };

                await context.MasterSequence.AddAsync(seq);
            }
            else
            {
                seq.SeqNo += 1;
            }

            await repository.SaveChangesAsync();

            string runningNumber = seq.SeqNo.ToString("D4");
            return $"{prefix}{datePart}{runningNumber}";
        }
    }
}
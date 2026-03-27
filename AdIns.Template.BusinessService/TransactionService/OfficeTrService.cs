using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Office;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class OfficeTrService : BaseService, IOfficeTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private IOfficeTrObService iOfficeTrObService;
        private IEmployeeTrService iEmployeeTrService;

        public OfficeTrService(
            TemplateContext context,
            IHttpContextAccessor httpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IOfficeTrObService iOfficeTrObService,
            IEmployeeTrService iEmployeeTrService) : base(httpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iOfficeTrObService = iOfficeTrObService;
            this.iEmployeeTrService = iEmployeeTrService;
        }

        public async Task AddEditOffice(ReqAddEditOfficeObj request)
        {
            Office office;

            if (request.OfficeId.HasValue)
            {
                office = await iOfficeTrObService.GetOfficeById(request.OfficeId.Value);
                if (office == null)
                    throw new Exception("Office not found");

                office.OfficeName = request.OfficeName;
                office.MainBranch = request.MainBranch;
                office.OfficeParentId = request.OfficeParentId;
                office.OfficeAddress = request.OfficeAddress;
                office.OfficePhoneNumber = request.OfficePhoneNumber;
                office.RefZipcodeId = request.RefZipcodeId;
                office.IsActive = request.IsActive;
            }
            else
            {
                office = new Office
                {
                    OfficeCode = await GenerateOfficeCode(),
                    OfficeName = request.OfficeName,
                    MainBranch = request.MainBranch,
                    OfficeParentId = request.OfficeParentId,
                    OfficeAddress = request.OfficeAddress,
                    OfficePhoneNumber = request.OfficePhoneNumber,
                    RefZipcodeId = request.RefZipcodeId,
                    IsActive = true
                };

                await repository.AddAsync(office);
            }

            await repository.SaveChangesAsync();

            await HandleEmployeeAssignment(request, office);

            await repository.SaveChangesAsync();
        }

        private async Task ValidateEmployees(List<Employee> employees, long officeId)
        {
            if (employees.Any(x => x.EmployeeStatus != "Active"))
                throw new Exception("Employee Harus aktif");

            if (employees.Any(x => x.OfficeId != null && x.OfficeId != officeId))
                throw new Exception("Employee sudah di daftarkan di office lain");

            if (employees.Count > 0 &&
                employees.All(x => x.ContractStatus == "Intern"))
                throw new Exception("Office tidak boleh semua Intern");
        }

        private async Task HandleEmployeeAssignment(ReqAddEditOfficeObj request, Office office)
        {
            var requestIds = request.Employees?
                .Select(x => x.EmployeeId)
                .ToList() ?? new List<long>();

            var existingEmployees = request.OfficeId.HasValue
                ? await iOfficeTrObService.GetEmployeesByOfficeId(office.OfficeId)
                : new List<Employee>();

            var requestEmployees = await iOfficeTrObService.GetEmployeesByIds(requestIds);

            // VALIDATION
            await ValidateEmployees(requestEmployees, office.OfficeId);

            // COMPARE
            var existingIds = existingEmployees.Select(x => x.EmployeeId).ToList();

            var toAdd = requestEmployees
                .Where(x => !existingIds.Contains(x.EmployeeId))
                .ToList();

            var toRemove = existingEmployees
                .Where(x => !requestIds.Contains(x.EmployeeId))
                .ToList();

            // ASSIGN

            foreach (var emp in toAdd)
            {
                emp.OfficeId = office.OfficeId;
                emp.AssignedStatus = CommonConstant.ASSIGNED_EMPLOYEE;

                await iEmployeeTrService.AddEmployeeHistory(emp);
            }

            // UNASSIGN
            foreach (var emp in toRemove)
            {
                emp.OfficeId = null;
                emp.AssignedStatus = CommonConstant.UNASSIGNED_EMPLOYEE;

                await iEmployeeTrService.AddEmployeeHistory(emp);
            }
        }

        private async Task<string> GenerateOfficeCode()
        {
            const string prefix = "OFF";
            string todayStr = DateTime.Now.ToString("yyMMdd");
            string seq = $"{prefix}{todayStr}";

            var ms = await context.MasterSequences
                .FirstOrDefaultAsync(x =>
                    x.MasterSeqCode == prefix &&
                    x.SequenceName == seq);

            int nextSeq;
            if (ms == null)
            {
                nextSeq = 1;
                ms = new MasterSequence
                {
                    MasterSeqCode = prefix,
                    SequenceName = seq,
                    SeqNo = nextSeq
                };

                await repository.AddAsync(ms);
            }
            else
            {
                ms.SeqNo += 1;
                nextSeq = ms.SeqNo;
            }

            await repository.SaveChangesAsync();
            return $"{prefix}{todayStr}{nextSeq:D4}";
        }
    }
}

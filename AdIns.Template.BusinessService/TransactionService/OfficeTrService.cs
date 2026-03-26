using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Office;
using AdIns.Template.Interface.TransactionService;
using AdIns.Template.Interface;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Exp.ExceptionCustomType;

namespace AdIns.Template.BusinessService.TransactionService.Office
{
    public class OfficeTrService : BaseService, IOfficeTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;

        public OfficeTrService(
            TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IIntegrationService iIntegrationService,
            IConfiguration iConfiguration)
            : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iIntegrationService = iIntegrationService;
            this.iConfiguration = iConfiguration;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditOffice(ReqAddEditOfficeObj req)
        {
            AdIns.Template.DataModel.Entities.Office office;
            bool isAdd = req.OfficeId == 0;

            if (!isAdd)
            {
                office = await context.Office.FirstOrDefaultAsync(x => x.OfficeId == req.OfficeId);
                if (office == null) throw new Exception("Office not found");

                office.OfficeName = req.OfficeName;
                office.OfficeParentId = req.MainBranch ? (long?)null : req.OfficeParentId;
                office.OfficeAddress = req.OfficeAddress;
                office.OfficePhoneNumber = req.OfficePhoneNumber;
                office.RefZipcodeId = req.RefZipcodeId;
            }
            else
            {
                office = new AdIns.Template.DataModel.Entities.Office
                {
                    OfficeCode = await GenerateOfficeCode(),
                    OfficeName = req.OfficeName,
                    MainBranch = req.MainBranch,
                    OfficeParentId = req.MainBranch ? (long?)null : req.OfficeParentId,
                    OfficeAddress = req.OfficeAddress,
                    OfficePhoneNumber = req.OfficePhoneNumber,
                    RefZipcodeId = req.RefZipcodeId,
                    IsActive = true
                };
                await repository.AddAsync(office);
            }

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (DbUpdateException dbEx)
            {
                throw new Exception($"Database Error: {dbEx.InnerException?.Message ?? dbEx.Message}");
            }

            var employeeCodes = req.EmployeeList?
                .Select(e => e.EmployeeCode)
                .Where(c => !string.IsNullOrEmpty(c))
                .ToList() ?? new List<string>();

            await ProcessOfficeEmployeesAsync(office.OfficeId, employeeCodes);

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error saving changes: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        private async Task ProcessOfficeEmployeesAsync(long officeId, List<string> requestedEmployeeCodes)
        {
            var requestedEmployees = await context.Employee
                .Where(e => requestedEmployeeCodes.Contains(e.EmployeeCode))
                .ToListAsync();

            var currentEmployees = await context.Employee
                .Where(e => e.OfficeId == officeId)
                .ToListAsync();

            if (requestedEmployees.Any())
            {
                if (requestedEmployees.All(e => e.ContractStatus == "Intern"))
                    throw new Exception("Office tidak boleh diisi karyawan Intern semua.");

                foreach (var emp in requestedEmployees)
                {
                    if (emp.EmployeeStatus != "Active")
                        throw new Exception($"Employee {emp.EmployeeName} tidak aktif.");
                    if (emp.OfficeId != null && emp.OfficeId != officeId)
                        throw new Exception($"Employee {emp.EmployeeName} sudah di office lain.");
                }
            }

            // Remove employees
            var employeesToRemove = currentEmployees
                .Where(c => !requestedEmployeeCodes.Contains(c.EmployeeCode)).ToList();
            foreach (var emp in employeesToRemove)
            {
                emp.OfficeId = null;
                emp.AssignedStatus = "Unassigned";
            }

            // Add new employees + Integration Engine
            var currentEmployeeCodes = currentEmployees.Select(e => e.EmployeeCode).ToList();
            var employeesToAdd = requestedEmployees
                .Where(r => !currentEmployeeCodes.Contains(r.EmployeeCode)).ToList();

            foreach (var emp in employeesToAdd)
            {
                emp.OfficeId = officeId;
                emp.AssignedStatus = "Assigned";
            }
        }

        private async Task<string> GenerateOfficeCode()
        {
            var today = DateTime.Now.ToString("yyMMdd");
            var seq = await context.MasterSequence.FirstOrDefaultAsync(x => x.MasterSequenceCode == "OFFICE");
            if (seq == null) throw new Exception("Sequence OFFICE tidak ditemukan");
            seq.SeqNo += 1;
            return $"OFF{today}{seq.SeqNo.ToString().PadLeft(4, '0')}";
        }
    }
}
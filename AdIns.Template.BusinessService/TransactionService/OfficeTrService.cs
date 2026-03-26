using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.License.Models;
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
using System.Collections.Generic;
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

            var employeeIds = req.ListEmployeeObj?.Select(x => x.EmployeeId).ToList()
                 ?? new List<long>();

            if (employeeIds.Count == 0)
                throw new Exception("Employee list is empty");

            var employees = await context.Employee
                .Where(x => employeeIds.Contains(x.EmployeeId))
                .AsTracking()
                .ToListAsync();

            foreach (var e in employees)
            {
                if (e.EmployeeStatus != "Active")
                    throw new Exception($"Employee {e.EmployeeId} is not active");

                if (e.AssignedStatus != "Unassigned")
                    throw new Exception($"Employee {e.EmployeeCode} already assigned");

                if (e.OfficeId != null)
                    throw new Exception($"Employee {e.EmployeeCode} already assigned to another office");

                e.OfficeId = newOffice.OfficeId;
                e.AssignedStatus = "Assigned";

                context.Entry(e).State = EntityState.Modified;
            }

            await repository.SaveChangesAsync();

            return new ResOfficeObj
            {
                OfficeId = newOffice.OfficeId,
                OfficeCode = newOffice.OfficeCode,
                OfficeName = newOffice.OfficeName,
                OfficeAddress = newOffice.OfficeAddress,
                MainBranch = newOffice.MainBranch,
                IsActive = newOffice.IsActive,
                OfficeParentId = newOffice.OfficeParentId,
                OfficePhoneNumber = newOffice.OfficePhoneNumber,
                RefZipcodeId = newOffice.RefZipcodeId,
                Employees = employees.Select(e => new ResEmployeeObj
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = e.EmployeeName
                }).ToList()
            };
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResOfficeObj> EditOfficeAndEmployees(ReqEditOfficeAndEmployeesObj req)
        {
            var office = await context.Office
                .Include(x => x.Employees)
                .FirstOrDefaultAsync(x => x.OfficeId == req.OfficeId);

            if (office == null)
                throw new Exception("Office not found");

            office.OfficeName = req.OfficeName;
            office.OfficeAddress = req.OfficeAddress;
            office.MainBranch = req.MainBranch;
            office.IsActive = req.IsActive;
            office.OfficeParentId = req.OfficeParentId;
            office.OfficePhoneNumber = req.OfficePhoneNumber;
            office.RefZipcodeId = req.RefZipcodeId;

            var newIds = req.ListEmployeeObj?.Select(x => x.EmployeeId).ToList()
                         ?? new List<long>();

            var currentEmployees = await context.Employee
                .Where(x => x.OfficeId == office.OfficeId)
                .AsTracking()
                .ToListAsync();

            var currentIds = currentEmployees.Select(x => x.EmployeeId).ToList();

            //remove range
            var removed = currentEmployees
                .Where(x => !newIds.Contains(x.EmployeeId))
                .ToList();

            foreach (var emp in removed)
            {
                emp.OfficeId = null;
                emp.AssignedStatus = "Unassigned";

                context.Entry(emp).State = EntityState.Modified;
            }

            // tambah employee
            var addedIds = newIds
                .Where(x => !currentIds.Contains(x))
                .ToList();

            var employees = await context.Employee
                .Where(x => addedIds.Contains(x.EmployeeId))
                .AsTracking()
                .ToListAsync();

            foreach (var e in employees)
            {
                if (e.EmployeeStatus != "Active")
                    throw new Exception($"Employee {e.EmployeeId} is not active");

                if (e.AssignedStatus != "Unassigned")
                    throw new Exception($"Employee {e.EmployeeCode} already assigned");

                if (e.OfficeId != null)
                    throw new Exception($"Employee {e.EmployeeCode} already assigned to another office");

                e.OfficeId = office.OfficeId;
                e.AssignedStatus = "Assigned";

                context.Entry(e).State = EntityState.Modified;
            }

            await repository.SaveChangesAsync();

            //return new ResOfficeObj
            //{
            //    OfficeId = newOffice.OfficeId,
            //    OfficeCode = newOffice.OfficeCode,
            //    OfficeName = newOffice.OfficeName,
            //    OfficeAddress = newOffice.OfficeAddress,
            //    MainBranch = newOffice.MainBranch,
            //    IsActive = newOffice.IsActive,
            //    OfficeParentId = newOffice.OfficeParentId,
            //    OfficePhoneNumber = newOffice.OfficePhoneNumber,
            //    RefZipcodeId = newOffice.RefZipcodeId,
            //    Employees = employees.Select(e => new ResEmployeeObj
            //    {
            //        EmployeeId = e.EmployeeId,
            //        EmployeeName = e.EmployeeName
            //    }).ToList()
            //};

            //if (newIds.Count > 0)
            //{
            //    var allEmployees = await context.Employee
            //        .Where(x => newIds.Contains(x.EmployeeId))
            //        .ToListAsync();

            //    if (allEmployees.All(x => x.ContractStatus == "Intern"))
            //    {
            //        throw new Exception("Office cannot be filled with only interns");
            //    }
            //}

            //await repository.SaveChangesAsync();

            
            //var finalEmployees = await context.Employee
            //    .Where(x => x.OfficeId == office.OfficeId)
            //    .ToListAsync();

            return new ResOfficeObj
            {
                OfficeId = office.OfficeId,
                OfficeCode = office.OfficeCode,
                OfficeName = office.OfficeName,
                OfficeAddress = office.OfficeAddress,
                MainBranch = office.MainBranch,
                IsActive = office.IsActive,
                OfficeParentId = office.OfficeParentId,
                OfficePhoneNumber = office.OfficePhoneNumber,
                RefZipcodeId = office.RefZipcodeId,

                Employees = employees.Select(e => new ResEmployeeObj
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = e.EmployeeName,
                    EmployeeCode = e.EmployeeCode,
                    EmployeeStatus = e.EmployeeStatus,
                    AssignedStatus = e.AssignedStatus,
                    ContractStatus = e.ContractStatus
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
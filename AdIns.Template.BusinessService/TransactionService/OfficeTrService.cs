using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel;
using AdIns.Template.DTO.Request.Office;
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
        private readonly TemplateContext context;
        private readonly IRepository repository;

        public OfficeTrService(
            TemplateContext context, 
            Func<BaseDbContext, IRepository> repository,
            IHttpContextAccessor accessor)
            : base(accessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        #region MASTER SEQUENCE
        private async Task<int> GetNextSequence(string sequenceName)
        {
            var seq = await context.MasterSequence
                .FirstOrDefaultAsync(x => x.SequenceName == sequenceName);

            if (seq == null)
            {
                seq = new MasterSequence
                {
                    MasterSeqCode = sequenceName,
                    SequenceName = sequenceName,
                    SeqNo = 1
                };

                // Menggunakan repository.AddAsync agar usr_crt terisi otomatis
                await repository.AddAsync(seq);
            }
            else
            {
                seq.SeqNo += 1;
                // Untuk update, EF change tracking biasanya sudah cukup, 
                // tapi pastikan kolom usr_upd/dtm_upd dihandle oleh repository/context
            }

            await repository.SaveChangesAsync();
            return seq.SeqNo;
        }
        #endregion

        #region ADD OFFICE
        [Decorate(typeof(TransactionHandler))]
        public async Task AddOffice(ReqAddOfficeObj req)
        {
            // 1. Ambil Sequence
            int seqNo = await GetNextSequence("OFFICE");

            string officeCode = "OFF" + DateTime.Now.ToString("yyMMdd") + seqNo.ToString("D4");

            // 2. Inisialisasi Office
            var office = new Office
            {
                OfficeCode = officeCode,
                OfficeName = req.OfficeName,
                MainBranch = req.MainBranch,
                OfficeParentId = req.MainBranch ? null : req.OfficeParentId,
                OfficeAddress = req.OfficeAddress,
                OfficePhoneNumber = req.OfficePhoneNumber,
                RefZipcodeId = req.RefZipcodeId,
                IsActive = true
            };

            // Menggunakan repository agar audit column terisi
            await repository.AddAsync(office);
            await repository.SaveChangesAsync();

            // 3. Assign Employees jika ada
            if (req.Employees != null && req.Employees.Count > 0)
            {
                foreach (var emp in req.Employees)
                {
                    var employee = await context.Employee
                        .FirstOrDefaultAsync(x => x.EmployeeId == emp.EmployeeId);

                    if (employee == null)
                        throw new Exception($"Employee with ID {emp.EmployeeId} not found");

                    if (employee.EmployeeStatus != "Active")
                        throw new Exception($"Employee {employee.EmployeeName} must be Active");

                    if (employee.OfficeId != null)
                        throw new Exception($"Employee {employee.EmployeeName} already assigned to another office");

                    employee.OfficeId = office.OfficeId;
                    employee.AssignedStatus = "Assigned";
                }
            }

            await repository.SaveChangesAsync();
        }
        #endregion

        #region EDIT OFFICE
        [Decorate(typeof(TransactionHandler))]
        public async Task EditOffice(ReqEditOfficeObj req)
        {
            var office = await context.Office
                .FirstOrDefaultAsync(x => x.OfficeId == req.OfficeId);

            if (office == null)
                throw new Exception("Office not found");

            office.OfficeName = req.OfficeName;
            office.OfficeParentId = req.OfficeParentId;
            office.OfficeAddress = req.OfficeAddress;
            office.OfficePhoneNumber = req.OfficePhoneNumber;
            office.RefZipcodeId = req.RefZipcodeId;

            // Logika Update Employee Mapping
            var existingEmployees = await context.Employee
                .Where(x => x.OfficeId == office.OfficeId)
                .ToListAsync();

            var newEmployeeIds = req.Employees?
                .Select(x => x.EmployeeId)
                .ToList() ?? new List<long>();

            // Remove employees yang tidak ada di request baru
            foreach (var emp in existingEmployees)
            {
                if (!newEmployeeIds.Contains(emp.EmployeeId))
                {
                    emp.OfficeId = null;
                    emp.AssignedStatus = "Unassigned";
                }
            }

            // Add employees baru
            foreach (var empId in newEmployeeIds)
            {
                var employee = await context.Employee
                    .FirstOrDefaultAsync(x => x.EmployeeId == empId);

                if (employee == null)
                    throw new Exception("Employee not found");

                if (employee.OfficeId == null)
                {
                    employee.OfficeId = office.OfficeId;
                    employee.AssignedStatus = "Assigned";
                }
                else if (employee.OfficeId != office.OfficeId)
                {
                    throw new Exception($"Employee {employee.EmployeeName} already assigned to another office");
                }
            }

            await repository.SaveChangesAsync();
        }
        #endregion
    }
}
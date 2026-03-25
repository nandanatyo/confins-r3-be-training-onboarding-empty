using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Office;
using AdIns.Template.DTO.Response.Office;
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
        private TemplateContext context;
        private IRepository repository;
        private readonly IEmployeeTrService iEmployeeTrService;

        public OfficeTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository, IEmployeeTrService iEmployeeTrService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iEmployeeTrService = iEmployeeTrService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Office> AddEditOffice(ReqAddEditOfficeObj req)
        {
            Office office;
            if (req.OfficeId == 0) // ADD MODE
            {
                office = new Office();
                office.OfficeCode = await GenerateOfficeCode();
                office.IsActive = true;
                await repository.AddAsync(office);
            }
            else // EDIT MODE
            {
                office = await context.Office.FindAsync(req.OfficeId);
                if (office == null) throw new Exception("Office data not found.");
                office.IsActive = req.IsActive;
            }

            // Mapping dari Request
            office.OfficeName = req.OfficeName.ToUpper();
            office.MainBranch = req.MainBranch;
            office.OfficeAddress = req.OfficeAddress;
            office.OfficePhoneNumber = req.OfficePhoneNumber;
            office.RefZipcodeId = req.RefZipcodeId;

            // Business Logic: Jika Main Branch, ParentId harus 0
            office.OfficeParentId = req.MainBranch ? 0 : (req.OfficeParentId ?? 0);

            await repository.SaveChangesAsync();

            // --- Logic Employee Assignment (Grid Subsection) ---
            var reqEmpIds = req.ListEmployees ?? new List<long>();

            // 1. Remove employees yang tidak ada lagi di list grid
            var removedEmps = await context.Employee
                .Where(x => x.OfficeId == office.OfficeId && !reqEmpIds.Contains(x.EmployeeId))
                .ToListAsync();

            /*foreach (var emp in removedEmps)
            {
                emp.OfficeId = null;
                emp.AssignedStatus = "Unassigned";
                await iEmployeeTrService.AddEmployeeHistory(emp, await iEmployeeTrService.GetNextUpdateSeq(emp.EmployeeId));
            }

            // 2. Assign/Update employees baru
            if (reqEmpIds.Any())
            {
                var targetEmps = await context.Employee.Where(x => reqEmpIds.Contains(x.EmployeeId)).ToListAsync();
                foreach (var emp in targetEmps)
                {
                    emp.OfficeId = office.OfficeId;
                    emp.AssignedStatus = "Assigned";
                    await iEmployeeTrService.AddEmployeeHistory(emp, await iEmployeeTrService.GetNextUpdateSeq(emp.EmployeeId));
                }
            }*/

            await repository.SaveChangesAsync();
            return office;
        }

        public async Task<string> GenerateOfficeCode()
        {
            string prefix = "OFF";
            string datePart = DateTime.Now.ToString("yyMMdd");
            string fullPrefix = prefix + datePart;

            MasterSequence ms = await context.MasterSequence
                .FirstOrDefaultAsync(x => x.MasterSequenceCode == "OFF_CODE"); // Menggunakan master seq konstan atau harian

            if (ms == null)
            {
                ms = new MasterSequence { MasterSequenceCode = "OFF_CODE", SequenceName = "Office Seq", SeqNo = 1 };
                await context.AddAsync(ms);
            }

            string finalCode = $"{prefix}{datePart}{ms.SeqNo:D4}";
            ms.SeqNo += 1; // Increment

            await repository.SaveChangesAsync();
            return finalCode;
        }

        public async Task<ResOfficeObj> GetOfficeDetailView(long officeId)
        {
            var data = await (from o in context.Office
                              join z in context.RefZipCode on o.RefZipcodeId equals z.RefZipcodeId
                              join p in context.Office on o.OfficeParentId equals p.OfficeId into leftParent
                              from p in leftParent.DefaultIfEmpty()
                              where o.OfficeId == officeId
                              select new ResOfficeObj
                              {
                                  OfficeId = o.OfficeId,
                                  OfficeCode = o.OfficeCode,
                                  OfficeName = o.OfficeName,
                                  MainBranch = o.MainBranch,
                                  OfficeAddress = o.OfficeAddress,
                                  Status = o.IsActive ? "Active" : "Inactive",
                                  ParentName = p != null ? p.OfficeName : "-",
                                  ZipCode = z.Zipcode,
                                  Kelurahan = z.Kelurahan,
                                  Kecamatan = z.Kecamatan,
                                  Kota = z.Kota
                              }).FirstOrDefaultAsync();

            return data;
        }
    }
}

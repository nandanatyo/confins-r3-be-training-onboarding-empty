using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.request.office;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class OfficeTrService : BaseService, IOfficeTrService
    {

        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IOfficeTrObService officeTrObService;
        private readonly IEmployeeTrService employeeTrService;

        public OfficeTrService(
            TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IOfficeTrObService officeTrObService,
            IEmployeeTrService employeeTrService
        ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.officeTrObService = officeTrObService;
            this.employeeTrService = employeeTrService;
        }


        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditOffice(ReqAddEditOfficeObj req)
        {
            try
            {
                Office office;
                if (string.IsNullOrEmpty(req.OfficeCode))
                {
                    string officeCode = await officeTrObService.GenerateOfficeCode();

                    office = new Office
                    {
                        OfficeCode = officeCode,
                        OfficeName = req.OfficeName,
                        MainBranch = req.MainBranch,
                        OfficeParentId = (req.OfficeParentId == 0 || req.OfficeParentId == null) ? null : req.OfficeParentId,
                        OfficeAddress = req.OfficeAddress,
                        OfficePhoneNumber = req.OfficePhoneNumber,
                        RefZipcodeId = req.RefZipcodeId,
                        IsActive = true
                    };

                    await repository.AddAsync(office);
                    await repository.SaveChangesAsync();

                    await AssignEmployeeToOffice(office.OfficeId, req.Employees);
                    
                }

                else
                {
                    office = await context.Offices
                        .FirstOrDefaultAsync(x => x.OfficeCode == req.OfficeCode);

                    if (office == null)
                        throw new Exception("Office tidak ditemukan");

                    office.OfficeName = req.OfficeName;
                    office.MainBranch = req.MainBranch;
                    office.OfficeParentId = (req.OfficeParentId == 0 || req.OfficeParentId == null) ? null : req.OfficeParentId;
                    office.OfficeAddress = req.OfficeAddress;
                    office.OfficePhoneNumber = req.OfficePhoneNumber;
                    office.RefZipcodeId = req.RefZipcodeId;

                    // await repository.SaveChangesAsync();

                    var oldEmployees = await context.Employees
                        .Where(x => x.OfficeId == office.OfficeId)
                        .ToListAsync();

                    foreach (var emp in oldEmployees)
                    {
                        emp.OfficeId = null;
                        emp.AssignedStatus = CommonConstant.ASSIGNED_STATUS_UNASSIGNED;
                        await employeeTrService.InsertEmployeeHistory(emp);
                    }

                    //  await repository.SaveChangesAsync();
                    await AssignEmployeeToOffice(office.OfficeId, req.Employees);
                }

                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"AddEditOffice failed: at step:  {ex.Message}", ex);
            }
        }

        private async Task AssignEmployeeToOffice(long officeId, List<ReqOfficeEmployeeObj> employees)
        {
            if (employees == null || !employees.Any())
                return;

            var empCodes = employees.Select(x => x.EmployeeCode).ToList();

            var empList = await context.Employees
                .Where(x => empCodes.Contains(x.EmployeeCode))
                .ToListAsync();

            if (empList.All(x => x.ContractStatus == CommonConstant.CONTRACT_STATUS_INTERN))
            throw new Exception("Satu kantor tidak boleh berisi anak magang semua!");

            foreach (var emp in empList)
            {
                emp.OfficeId = officeId;
                emp.AssignedStatus = CommonConstant.ASSIGNED_STATUS_ASSIGNED;
                await employeeTrService.InsertEmployeeHistory(emp);
            }
        }   
    }
}
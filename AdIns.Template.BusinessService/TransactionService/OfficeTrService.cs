using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.request.employeefamily;
using AdIns.Template.DTO.request.general;
using AdIns.Template.DTO.request.office;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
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
        private readonly IOfficeTrObService iOfficeTrObService;
        private readonly IEmployeeTrService iEmployeeTrService;

        public OfficeTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository, IOfficeTrObService iOfficeTrObService, IEmployeeTrService iEmployeeTrService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iOfficeTrObService = iOfficeTrObService;
            this.iEmployeeTrService = iEmployeeTrService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task <Office> AddEditOffice(ReqAddEditOfficeObj req)
        {
            ReqByIdObj reqById = new ReqByIdObj()
            {
                id = req.OfficeId
            };

            Office existingOffice = await iOfficeTrObService.GetOfficeByOfficeId(reqById);
            Office resultOffice;

            if (existingOffice == null)
            {
                Office addOffice = new Office()
                {
                    OfficeName = req.OfficeName.ToUpper(),
                    MainBranch = req.MainBranch,
                    OfficeParentId = (req.OfficeParentId == 0 && req.MainBranch == false) ? null : req.OfficeParentId,
                    OfficeAddress = req.OfficeAddress,
                    OfficePhoneNumber = req.OfficePhoneNumber,
                    OfficeCode = await GenerateOfficeCode(),
                    RefZipcodeId = req.RefZipcodeId,
                    IsActive = CommonConstant.OFFICE_ACTIVE
                };
                await repository.AddAsync(addOffice);
                await repository.SaveChangesAsync();
                resultOffice = addOffice;
            } else
            {
                existingOffice.OfficeName = req.OfficeName.ToUpper();
                existingOffice.MainBranch = req.MainBranch;
                existingOffice.OfficeParentId = (req.OfficeParentId == 0) ? null : req.OfficeParentId;
                existingOffice.OfficeAddress = req.OfficeAddress;
                existingOffice.OfficePhoneNumber = req.OfficePhoneNumber;
                existingOffice.RefZipcodeId = req.RefZipcodeId;
                resultOffice = existingOffice;
            }

            // Cek apakah di req ada employee yang ingin di assign ke office
            var employeeIds = req.ListEmployees?.Select(e => e.EmployeeId).ToList() ?? new List<long>();

            long currentOfficeId = resultOffice.OfficeId;

            var removedEmployees = await context.Employee
                .Where(x => x.OfficeId == currentOfficeId
                && !employeeIds.Contains(x.EmployeeId))
                .ToListAsync();

            foreach (var oldEmp in removedEmployees)
            {
                oldEmp.OfficeId = null;
                oldEmp.AssignedStatus = CommonConstant.EMPLOYEED_UNASSIGNED;
                int seq = await iEmployeeTrService.GetNextUpdateSeq(oldEmp.EmployeeId);
                await iEmployeeTrService.AddEmployeeHistory(oldEmp, seq);
            }

            if (employeeIds.Any())
            {
                var employeesToAssign = await context.Employee
                    .Where(x => employeeIds.Contains(x.EmployeeId))
                    .ToListAsync();

                if (employeesToAssign.Any(x => x.EmployeeStatus != CommonConstant.EMPLOYEE_ACTIVE))
                    throw new Exception("Hanya karyawan dengan status Active yang bisa didaftarkan.");

                if (employeesToAssign.Any(x => x.OfficeId != null && x.OfficeId != resultOffice.OfficeId))
                    throw new Exception("Beberapa karyawan sudah terdaftar di Office lain.");

                if (employeesToAssign != null && employeesToAssign.Any() &&
                    employeesToAssign.All(x => x.ContractStatus == CommonConstant.EMPLOYEE_INTERN))
                    throw new Exception("Satu Office tidak boleh berisi Intern semua.");

                foreach (var emp in employeesToAssign)
                {
                    // Update OfficeId karyawan tersebut ke ID kantor
                    emp.OfficeId = resultOffice.OfficeId;
                    emp.AssignedStatus = CommonConstant.EMPLOYEE_ASSIGNED;
                    // Tambahkan ke History
                    int nextSeq = await iEmployeeTrService.GetNextUpdateSeq(emp.EmployeeId);
                    await iEmployeeTrService.AddEmployeeHistory(emp, nextSeq);
                }
            }

            try
            {
                await repository.SaveChangesAsync();
                return resultOffice;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }
        public async Task<string> GenerateOfficeCode()
        {
            string todayDate = DateTime.Now.ToString("yyMMdd");
            string orderPrefix = "OFF";
            // Baca dari table mastersequence
            MasterSequence ms = await context.MasterSequence.Where(x => x.MasterSeqCode == orderPrefix).FirstOrDefaultAsync();
            int nextSequenceNo;
            if (ms == null)
            {
                // insert
                nextSequenceNo = 1;
                ms = new MasterSequence
                {
                    SequenceName = orderPrefix,
                    SeqNo = nextSequenceNo,
                    MasterSeqCode = orderPrefix
                };
                await context.AddAsync(ms);
            }
            else
            {
                // update
                nextSequenceNo = ms.SeqNo;
            }
            string OfficeCode = $"{orderPrefix}{todayDate}{nextSequenceNo:D4}";
            ms.SeqNo = ms.SeqNo + 1;
            await repository.SaveChangesAsync();
            return OfficeCode;
        }
    }
}

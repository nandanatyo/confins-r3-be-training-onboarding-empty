using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.request.employee;
using AdIns.Template.DTO.request.employeefamily;
using AdIns.Template.DTO.request.general;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class EmployeeTrService : BaseService, IEmployeeTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly IEmployeeTrObService iEmployeeTrObService;

        public EmployeeTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository, IEmployeeTrObService iEmployeeTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iEmployeeTrObService = iEmployeeTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Employee> AddEditEmployee(ReqAddEditEmployeeObj req)
        {
            ReqByIdObj reqById = new ReqByIdObj()
            {
                id = req.EmployeeId
            };

            Employee existingEmployee = await iEmployeeTrObService.GetEmployeeByEmployeeId(reqById);

            // Validate KTP Number apakah di database sudah ada
            Employee existKtp = await context.Employee.Where
                (x => x.KtpNo == req.KtpNo
                && x.EmployeeId != req.EmployeeId)
                .FirstOrDefaultAsync();

            // Jika ada yang kembar akan throw error duplicate data
            if (existKtp != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_DATA);
            }

            // Add employee
            Employee resultEmployee;
            if (existingEmployee == null)
            {

                Employee addEmployee = new Employee()
                {
                    EmployeeName = req.EmployeeName.ToUpper(),
                    OfficeId = (req.OfficeId == 0) ? null : req.OfficeId,
                    KtpNo = req.KtpNo,
                    IsMarried = req.IsMarried,
                    Gender = req.Gender.ToUpper(),
                    JoinDt = req.JoinDt,
                    EmployeeAddress = req.EmployeeAddress,
                    EmployeePhoneNumber = req.EmployeePhoneNumber,
                    ContractStatus = req.ContractStatus.ToUpper(),
                    RefZipcodeId = req.RefZipcodeId,
                    EmployeeStatus = "Active",
                    AssignedStatus = "Unassigned",
                    EmployeeCode = await GenerateEmployeeCode()
                };
                // Add employee family dalam bentuk list
                List<ReqEmployeeFamily> listReq = req.ListEmployeeFamily;
                foreach (ReqEmployeeFamily family in listReq)
                {
                    EmployeeFamily newEmployeeFamily = new EmployeeFamily()
                    {
                        FamilyName = family.FamilyName,
                        RefFamilyRelationId = family.RefFamilyRelationId,
                        FamilyAddress = family.FamilyAddress,
                        FamilyPhoneNumber = family.FamilyPhoneNumber
                    };
                    addEmployee.Employee_EmployeeFamily.Add(newEmployeeFamily);
                }
                await repository.AddAsync(addEmployee);
                await repository.SaveChangesAsync();
                await SyncEmployeeTaxScheme(addEmployee);
                await AddEmployeeHistory(addEmployee, 1);
                resultEmployee = addEmployee;
            }
            else
            {
                // Edit employee
                existingEmployee.EmployeeName = req.EmployeeName.ToUpper();
                existingEmployee.OfficeId = (req.OfficeId == 0) ? null : req.OfficeId;
                existingEmployee.KtpNo = req.KtpNo;
                existingEmployee.IsMarried = req.IsMarried;
                existingEmployee.Gender = req.Gender.ToUpper();
                existingEmployee.JoinDt = req.JoinDt;
                existingEmployee.EmployeeAddress = req.EmployeeAddress;
                existingEmployee.EmployeePhoneNumber = req.EmployeePhoneNumber;
                existingEmployee.ContractStatus = req.ContractStatus.ToUpper();
                existingEmployee.RefZipcodeId = req.RefZipcodeId;

                // Delete semua list employee family
                var existingFamily = context.EmployeeFamily.Where(x => x.EmployeeId == req.EmployeeId).ToList();
                if (existingFamily.Any())
                {
                    context.EmployeeFamily.RemoveRange(existingFamily);
                }

                // Insert ulang list employee family
                List<ReqEmployeeFamily> listReq = req.ListEmployeeFamily;
                foreach (ReqEmployeeFamily family in listReq)
                {
                    EmployeeFamily newEmployeeFamily = new EmployeeFamily()
                    {
                        FamilyName = family.FamilyName,
                        RefFamilyRelationId = family.RefFamilyRelationId,
                        FamilyAddress = family.FamilyAddress,
                        FamilyPhoneNumber = family.FamilyPhoneNumber
                    };
                    existingEmployee.Employee_EmployeeFamily.Add(newEmployeeFamily);
                }
                await SyncEmployeeTaxScheme(existingEmployee);
                int nextSeq = await GetNextUpdateSeq(existingEmployee.EmployeeId);
                await AddEmployeeHistory(existingEmployee, nextSeq);
                resultEmployee = existingEmployee;
            }

            try
            {
                await repository.SaveChangesAsync();
                return resultEmployee;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task ResignEmployee(ReqResignEmployeeObj req)
        {
            ReqByIdObj reqById = new ReqByIdObj()
            {
                id = req.EmployeeId
            };

            Employee existingEmployee = await iEmployeeTrObService.GetEmployeeByEmployeeId(reqById);

            if (existingEmployee == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            existingEmployee.EmployeeStatus = "Inactive";
            existingEmployee.AssignedStatus = "Unassigned";
            existingEmployee.OfficeId = null;

            int nextSeq = await GetNextUpdateSeq(existingEmployee.EmployeeId);
            await AddEmployeeHistory(existingEmployee, nextSeq);
            await repository.SaveChangesAsync();
        }

        public async Task<string> GenerateEmployeeCode()
        {
            string todayDate = DateTime.Now.ToString("yyMMdd");
            string orderPrefix = "EMP";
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
            string EmployeeCode = $"{orderPrefix}{todayDate}{nextSequenceNo:D4}";
            ms.SeqNo = ms.SeqNo + 1;
            await repository.SaveChangesAsync();
            return EmployeeCode;
        }

        public async Task AddEmployeeHistory(Employee emp, int updateSeq)
        {
            EmployeeHistory history = new EmployeeHistory()
            {
                EmployeeId = emp.EmployeeId,
                EmployeeName = emp.EmployeeName,
                EmployeeCode = emp.EmployeeCode,
                OfficeId = (emp.OfficeId == 0) ? null : emp.OfficeId,
                KtpNo = emp.KtpNo,
                IsMarried = emp.IsMarried,
                Gender = emp.Gender,
                JoinDt = emp.JoinDt,
                EmployeeAddress = emp.EmployeeAddress,
                EmployeePhoneNumber = emp.EmployeePhoneNumber,
                RefZipcodeId = emp.RefZipcodeId,
                ContractStatus = emp.ContractStatus,
                EmployeeStatus = emp.EmployeeStatus,
                AssignedStatus = emp.AssignedStatus,
                UpdateSeq = updateSeq
            };
            await repository.AddAsync(history);
        }

        public async Task<int> GetNextUpdateSeq(long employeeId)
        {
            int? lastSeq = await context.EmployeeHistory
                .Where(x => x.EmployeeId == employeeId)
                .MaxAsync(x => (int?)x.UpdateSeq);

            return (lastSeq ?? 0) + 1;
        }

        public async Task SyncEmployeeTaxScheme(Employee emp)
        {
            var existingTax = context.EmpTaxScheme.Where(x => x.EmployeeId == emp.EmployeeId);
            if (existingTax.Any())
            {
                context.EmpTaxScheme.RemoveRange(existingTax);
            }

            var refTaxSchemes = await context.RefTaxScheme
                .Where(x => x.ContractStatus == emp.ContractStatus)
                .ToListAsync();

            if (refTaxSchemes.Any())
            {
                foreach (var refTax in refTaxSchemes)
                {
                    EmpTaxScheme newTax = new EmpTaxScheme()
                    {
                        EmployeeId = emp.EmployeeId,
                        EmpItemKey = refTax.ItemKey,
                        RefTaxSchemeId = refTax.RefTaxSchemeId
                    };

                    await context.EmpTaxScheme.AddAsync(newTax);
                }
            }
        }
    }
}

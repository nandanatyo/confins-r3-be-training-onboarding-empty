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

            // Add employee
            Employee resultEmployee;
            if(existingEmployee == null)
            {
                // Validate KTP Number apakah di database sudah ada
                Employee existKtp = await context.Employee.Where
                    (x => x.KtpNo == req.KtpNo
                    && x.EmployeeId == req.EmployeeId)
                    .FirstOrDefaultAsync();

                // Jika ada yang kembar akan throw error duplicate data
                if (existKtp != null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DUPL_DATA);
                }

                Employee addEmployee = new Employee()
                {
                    EmployeeName = req.EmployeeName,
                    KtpNo = req.KtpNo,
                    IsMarried = req.IsMarried,
                    Gender = req.Gender,
                    JoinDt = req.JoinDt,
                    EmployeeAddress = req.EmployeeAddress,
                    EmployeePhoneNumber = req.EmployeePhoneNumber,
                    ContractStatus = req.ContractStatus,
                    RefZipcodeId = req.RefZipcodeId,
                    EmployeeStatus = "Active",
                    AssignedStatus = "Unassigned",
                    EmployeeCode = GenerateEmployeeCode().Result
                };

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
                resultEmployee = addEmployee;
            } else
            {
                existingEmployee.EmployeeName = req.EmployeeName;
                existingEmployee.EmployeeName = req.EmployeeName;
                existingEmployee.KtpNo = req.KtpNo;
                existingEmployee.IsMarried = req.IsMarried;
                existingEmployee.Gender = req.Gender;
                existingEmployee.JoinDt = req.JoinDt;
                existingEmployee.EmployeeAddress = req.EmployeeAddress;
                existingEmployee.EmployeePhoneNumber = req.EmployeePhoneNumber;
                existingEmployee.ContractStatus = req.ContractStatus;
                existingEmployee.RefZipcodeId = req.RefZipcodeId;

                var existingFamily = context.EmployeeFamily.Where(x => x.EmployeeId == req.EmployeeId).ToList();
                if (existingFamily.Any())
                {
                    context.EmployeeFamily.RemoveRange(existingFamily);
                }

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

        public async Task ResignEmployee(ReqResignEmployeeObj req)
        {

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
    }
}

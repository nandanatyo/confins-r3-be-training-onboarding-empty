using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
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

        public EmployeeTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IEmployeeTrObService iEmployeeTrObService
            ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iEmployeeTrObService = iEmployeeTrObService;
        }



        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditEmployee(ReqAddEditEmployeeObj req)
        {
            ReqByIdObj reqByIdObj = new ReqByIdObj
            {
                Id = req.EmployeeId
            };

            Employee currentEmployee = await iEmployeeTrObService.GetEmployeeByEmployeeId(reqByIdObj);


            // Edit employee
            if (currentEmployee != null)
            {
                var existingKtp = await context.Employee
                    .FirstOrDefaultAsync(x => x.KtpNo == req.KtpNo && x.EmployeeId != currentEmployee.EmployeeId);

                if (existingKtp != null)
                    throw new Exception("KTP number already exists");


                string oldContractStatus = currentEmployee.ContractStatus;

                currentEmployee.EmployeeName = req.EmployeeName;
                currentEmployee.IsMarried = req.IsMarried;
                currentEmployee.JoinDt = req.JoinDt;
                currentEmployee.EmployeePhoneNumber = req.EmployeePhoneNumber;
                currentEmployee.KtpNo = req.KtpNo;
                currentEmployee.Gender = req.Gender;
                currentEmployee.EmployeeAddress = req.EmployeeAddress;
                currentEmployee.RefZipcodeId = req.RefZipcodeId;
                currentEmployee.ContractStatus = req.ContractStatus;


                var existingFamilies = context.EmployeeFamily
                    .Where(x => x.EmployeeId == currentEmployee.EmployeeId)
                    .ToList();

                if (existingFamilies.Any())
                    context.EmployeeFamily.RemoveRange(existingFamilies);

                if (req.EmployeeFamilyList?.ListEmployeeFamily != null)
                {
                    foreach (var family in req.EmployeeFamilyList.ListEmployeeFamily)
                    {
                        currentEmployee.EmployeeFamilies.Add(new EmployeeFamily
                        {
                            FamilyName = family.FamilyName,
                            RefFamilyRelationId = family.RefFamilyRelationId,
                            FamilyAddress = family.FamilyAddress,
                            FamilyPhoneNumber = family.FamilyPhoneNumber
                        });
                    }
                }


                if (oldContractStatus != req.ContractStatus)
                {
                    // Remove old tax scheme for replacement
                    var existingTax = context.EmpTaxScheme
                        .Where(x => x.EmployeeId == currentEmployee.EmployeeId)
                        .ToList();

                    if (existingTax.Any())
                        context.EmpTaxScheme.RemoveRange(existingTax);

                    // Get tax scheme from ref
                    var newTaxSchemes = await context.RefTaxScheme
                        .Where(x => x.ContractStatus == req.ContractStatus)
                        .ToListAsync();

                    // Insert new tax scheme
                    foreach (var tax in newTaxSchemes)
                    {
                        currentEmployee.EmpTaxSchemes.Add(new EmpTaxScheme
                        {
                            RefTaxSchemeId = tax.RefTaxSchemeId,
                            EmpItemKey = tax.ItemKey
                        });
                    }
                }
            }


            // Add employee
            else
            {
                var existingKtp = await context.Employee
                    .FirstOrDefaultAsync(x => x.KtpNo == req.KtpNo);

                if (existingKtp != null)
                    throw new Exception("KTP number already exists");

                Employee newEmployee = new Employee()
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
                    EmployeeCode = await GenerateEmployeeCode()
                };

                //foreach (var family in req.EmployeeFamilyList.ListEmployeeFamily)
                //{
                //    newEmployee.EmployeeFamilies.Add(new EmployeeFamily
                //    {
                //        FamilyName = family.FamilyName,
                //        RefFamilyRelationId = family.RefFamilyRelationId,
                //        FamilyAddress = family.FamilyAddress,
                //        FamilyPhoneNumber = family.FamilyPhoneNumber
                //    });   
                //}
                if (req.EmployeeFamilyList?.ListEmployeeFamily != null)
                {
                    foreach (var family in req.EmployeeFamilyList.ListEmployeeFamily)
                    {
                        newEmployee.EmployeeFamilies.Add(new EmployeeFamily
                        {
                            FamilyName = family.FamilyName,
                            RefFamilyRelationId = family.RefFamilyRelationId,
                            FamilyAddress = family.FamilyAddress,
                            FamilyPhoneNumber = family.FamilyPhoneNumber
                        });
                    }
                }

                await repository.AddAsync(newEmployee);
                await repository.SaveChangesAsync();


                // Tax scheme based on contract
                var taxSchemes = await context.RefTaxScheme
                    .Where(x => x.ContractStatus == newEmployee.ContractStatus)
                    .ToListAsync();

                // Insert into emp taxscheme
                foreach (var tax in taxSchemes)
                {
                    var empTax = new EmpTaxScheme
                    {
                        EmployeeId = newEmployee.EmployeeId,
                        RefTaxSchemeId = tax.RefTaxSchemeId,
                        EmpItemKey = tax.ItemKey
                    };

                    await context.EmpTaxScheme.AddAsync(empTax);
                }
            }

            await repository.SaveChangesAsync();
        }



        private async Task<string> GenerateEmployeeCode()
        {
            string prefix = "EMP";
            string datePart = DateTime.Now.ToString("yyMMdd");
            string sequenceName = $"{prefix}{datePart}";

            var sequence = await context.MasterSequence
                .FirstOrDefaultAsync(x => x.SequenceName == sequenceName);

            if (sequence == null)
            {
                sequence = new MasterSequence
                {
                    MasterSeqCode = prefix,
                    SequenceName = sequenceName,
                    SeqNo = 1
                };

                await context.MasterSequence.AddAsync(sequence);
            }
            else
            {
                sequence.SeqNo += 1;
            }


            return $"{sequenceName}{sequence.SeqNo.ToString("D4")}";
        }
    }
}

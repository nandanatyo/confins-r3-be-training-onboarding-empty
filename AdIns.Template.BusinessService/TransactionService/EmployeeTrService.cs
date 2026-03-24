using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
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
        private readonly IRefZipcodeTrObService iRefZipcodeTrObService;
        private readonly IRefTaxSchemeTrObService iRefTaxSchemeTrObService;
        private readonly IRefFamilyRelationTrObService iRefFamilyRelationTrObService;

        public EmployeeTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, IEmployeeTrObService iEmployeeTrObService, IRefZipcodeTrObService iRefZipcodeTrObService, IRefTaxSchemeTrObService iRefTaxSchemeTrObService, IRefFamilyRelationTrObService iRefFamilyRelationTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iEmployeeTrObService = iEmployeeTrObService;
            this.iRefZipcodeTrObService = iRefZipcodeTrObService;
            this.iRefTaxSchemeTrObService = iRefTaxSchemeTrObService;
            this.iRefFamilyRelationTrObService = iRefFamilyRelationTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Employee> AddEmployee(ReqAddEmployeeObj req)
        {
            Employee currentEmployee = iEmployeeTrObService.GetEmployeeByName(new ReqByNameObj { Name = req.EmployeeName }).Result;
            if (currentEmployee != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_EMPLOYEE_NAME, req.EmployeeName);
            }

            Employee newEmployee = new Employee()
            {
                EmployeeName = req.EmployeeName,
                EmployeeCode = GenerateEmployeeCode().Result,
                KtpNo = req.KtpNo,
                Gender = req.Gender,
                IsMarried = req.IsMarried,
                JoinDt = req.JoinDt,
                EmployeeAddress = req.EmployeeAddress,
                EmployeePhoneNumber = req.EmployeePhoneNumber,
                EmployeeStatus = CommonConstant.EMPLOYEE_STATUS_ACTIVE,
                AssignedStatus = CommonConstant.ASSIGNED_STATUS_UNASSIGNED
            };

            if (req.RefZipcodeId != 0)
            {
                RefZipcode refZipcode = iRefZipcodeTrObService.GetRefZipcodeById(new ReqByIdObj { Id = req.RefZipcodeId }).Result;
                if (refZipcode == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.REF_ZIPCODE_NOT_FOUND, new string[] { req.RefZipcodeId.ToString() });
                }
                newEmployee.RefZipcodeId = req.RefZipcodeId;
            }

            if (req.ContractStatus != null)
            {
                newEmployee.ContractStatus = req.ContractStatus;
                List<RefTaxScheme> refTaxSchemes = iRefTaxSchemeTrObService.GetListRefTaxSchemeByName(new ReqByNameObj { Name = req.ContractStatus }).Result;
                if (refTaxSchemes == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.REF_TAX_SCHEME_NOT_FOUND, new string[] { req.ContractStatus });
                }

                foreach (var item in refTaxSchemes)
                {
                    EmpTaxScheme newEmpTaxScheme = new EmpTaxScheme()
                    {
                        EmpItemKey = item.ItemKey,
                        RefTaxSchemeId = item.RefTaxSchemeId
                    };
                    newEmployee.EmpTaxSchemes.Add(newEmpTaxScheme);
                }
            }

            if (req.EmployeeFamilies != null)
            {
                foreach (var item in req.EmployeeFamilies)
                {
                    if (item.RefFamilyRelationId != 0)
                    {
                        RefFamilyRelation refFamilyRelation = iRefFamilyRelationTrObService.GetRefFamilyRelationById(new ReqByIdObj { Id = item.RefFamilyRelationId }).Result;
                        if (refFamilyRelation == null)
                        {
                            throw new AdInsCustomException(ExceptionConstant.REF_FAMILY_RELATION_NOT_FOUND, new string[] { item.RefFamilyRelationId.ToString() });
                        }

                        EmployeeFamily newEmployeeFamily = new EmployeeFamily()
                        {
                            FamilyName = item.FamilyName,
                            RefFamilyRelationId = item.RefFamilyRelationId,
                            FamilyAddress = item.FamilyAddress,
                            FamilyPhoneNumber = item.FamilyPhoneNumber
                        };
                        newEmployee.Families.Add(newEmployeeFamily);
                    }
                }
            }

            try
            {
                await repository.AddAsync(newEmployee);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }

            return newEmployee;
        }

        public async Task<Employee> UpdEmployee(ReqUpdEmployeeObj req)
        {
            Employee currentEmployee = iEmployeeTrObService.GetEmployeeByCode(new ReqByCodeObj { Code = req.EmployeeCode }).Result;
            if (currentEmployee == null)
            {
                throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_NOT_FOUND, req.EmployeeCode);
            }
            currentEmployee.EmployeeName = req.EmployeeName;
            currentEmployee.KtpNo = req.KtpNo;
            currentEmployee.Gender = req.Gender;
            currentEmployee.IsMarried = req.IsMarried;
            currentEmployee.JoinDt = req.JoinDt;
            currentEmployee.EmployeeAddress = req.EmployeeAddress;
            currentEmployee.EmployeePhoneNumber = req.EmployeePhoneNumber;
            currentEmployee.EmployeeStatus = CommonConstant.EMPLOYEE_STATUS_ACTIVE;
            currentEmployee.AssignedStatus = CommonConstant.ASSIGNED_STATUS_UNASSIGNED;

            if (req.RefZipcodeId != 0)
            {
                RefZipcode refZipcode = iRefZipcodeTrObService.GetRefZipcodeById(new ReqByIdObj { Id = req.RefZipcodeId }).Result;
                if (refZipcode == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.REF_ZIPCODE_NOT_FOUND, new string[] { req.RefZipcodeId.ToString() });
                }
                currentEmployee.RefZipcodeId = req.RefZipcodeId;
            }

            var empTaxScheme = context.EmpTaxScheme.Where(x => x.EmployeeId == currentEmployee.EmployeeId).ToList();
            context.RemoveRange(empTaxScheme);

            if (req.ContractStatus != null)
            {
                currentEmployee.ContractStatus = req.ContractStatus;
                List<RefTaxScheme> refTaxSchemes = iRefTaxSchemeTrObService.GetListRefTaxSchemeByName(new ReqByNameObj { Name = req.ContractStatus }).Result;
                if (refTaxSchemes == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.REF_TAX_SCHEME_NOT_FOUND, new string[] { req.ContractStatus });
                }

                foreach (var item in refTaxSchemes)
                {
                    EmpTaxScheme newEmpTaxScheme = new EmpTaxScheme()
                    {
                        EmpItemKey = item.ItemKey,
                        RefTaxSchemeId = item.RefTaxSchemeId
                    };
                    currentEmployee.EmpTaxSchemes.Add(newEmpTaxScheme);
                }
            }

            var families = context.EmployeeFamily.Where(x => x.EmployeeId == currentEmployee.EmployeeId).ToList();
            context.RemoveRange(families);

            if (req.EmployeeFamilies != null)
            {
                foreach (var item in req.EmployeeFamilies)
                {
                    if (item.RefFamilyRelationId != 0)
                    {
                        RefFamilyRelation refFamilyRelation = iRefFamilyRelationTrObService.GetRefFamilyRelationById(new ReqByIdObj { Id = item.RefFamilyRelationId }).Result;
                        if (refFamilyRelation == null)
                        {
                            throw new AdInsCustomException(ExceptionConstant.REF_FAMILY_RELATION_NOT_FOUND, new string[] { item.RefFamilyRelationId.ToString() });
                        }

                        EmployeeFamily newEmployeeFamily = new EmployeeFamily()
                        {
                            FamilyName = item.FamilyName,
                            RefFamilyRelationId = item.RefFamilyRelationId,
                            FamilyAddress = item.FamilyAddress,
                            FamilyPhoneNumber = item.FamilyPhoneNumber
                        };
                        currentEmployee.Families.Add(newEmployeeFamily);
                    }
                }
            }

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }

            return currentEmployee;
        }

        public async Task<string> GenerateEmployeeCode()
        {
            string TodayDate = DateTime.Now.ToString("yyMMdd");
            string orderPrefix = "EMP";

            MasterSequence ms = await context.MasterSequence.Where(x => x.MasterSeqCode == orderPrefix).FirstOrDefaultAsync();

            int nextSequenceNo;
            if (ms == null)
            {
                nextSequenceNo = 1;
                ms = new MasterSequence
                {
                    SequenceName = orderPrefix,
                    SequenceNo = nextSequenceNo,
                    MasterSeqCode = orderPrefix
                };
                await context.AddAsync(ms);
            }
            else
            {
                nextSequenceNo = ms.SequenceNo;
            }

            string orderNo = $"{orderPrefix}{TodayDate}{nextSequenceNo:D4}";
            ms.SequenceNo = nextSequenceNo + 1;
            await repository.SaveChangesAsync();
            return orderNo;
        }
    }
}

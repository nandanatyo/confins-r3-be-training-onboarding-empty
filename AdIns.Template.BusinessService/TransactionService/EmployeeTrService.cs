using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.EmployeeFamily;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.RefTaxScheme;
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
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IEmployeeTrObService iEmployeeTrObService;
        private readonly ITemplateGenericTrService iTemplateGenericTrService;
        private readonly IRefTaxSchemeTrObService iRefTaxSchemeTrObService;

        public EmployeeTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository, 
            IEmployeeTrObService iEmployeeTrObService, 
            ITemplateGenericTrService iTemplateGenericTrService,
            IRefTaxSchemeTrObService iRefTaxSchemeTrObService,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iEmployeeTrObService = iEmployeeTrObService;
            this.iTemplateGenericTrService = iTemplateGenericTrService;
            this.iRefTaxSchemeTrObService = iRefTaxSchemeTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditEmployee(ReqAddEditEmployeeAndFamilyObj req)
        {
            if (req == null)
            {
                throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_DATA_EMPTY);
            }

            if (string.IsNullOrEmpty(req.EmployeeCode))
            {
                Employee existingKTPUser = await context.Employee.Where(x => x.KtpNo == req.KtpNo)
                .FirstOrDefaultAsync();

                if (existingKTPUser != null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DUPL_KTP_USER);
                }

                string empCode = CommonConstant.EMPLOYEE_CODE_PREFIX;
                string employeeCode = await iTemplateGenericTrService.GenerateEmployeeCode(empCode);
                string assignStat = "Unasigned";
                string employeeStatus = "Active";

                Employee emp = new()
                {
                    EmployeeCode = employeeCode,
                    EmployeeName = req.EmployeeName,
                    KtpNo = req.KtpNo,
                    Gender = req.Gender,
                    IsMarried = req.IsMarried,
                    JoinDt = req.JoinDt,
                    EmployeeAddress = req.EmployeeAddress,
                    EmployeePhoneNumber = req.EmployeePhoneNumber,
                    EmployeeStatus = employeeStatus,
                    ContractStatus = req.ContractStatus,
                    AssignedStatus = assignStat,
                    RefZipcodeId = req.RefZipcodeId,
                };

                List<ReqEmployeeFamilyObj> employeeFamilies = req.ListEmployeeFamily;

                if (req.ListEmployeeFamily != null)
                {
                    foreach (var family in employeeFamilies)
                    {
                        EmployeeFamily empFamily = new()
                        {
                            RefFamilyRelationId = family.RefFamilyRelationId,
                            FamilyName = family.FamilyName,
                            FamilyAddress = family.FamilyAddress,
                            FamilyPhoneNumber = family.FamilyPhoneNumber,
                        };
                        emp.EmployeeFamilies.Add(empFamily);
                    }
                }

                emp.EmployeeHistories.Add(new EmployeeHistory
                {
                    EmployeeCode = employeeCode,
                    EmployeeName = req.EmployeeName,
                    KtpNo = req.KtpNo,
                    Gender = req.Gender,
                    IsMarried = req.IsMarried,
                    JoinDt = req.JoinDt,
                    EmployeeAddress = req.EmployeeAddress,
                    EmployeePhoneNumber = req.EmployeePhoneNumber,
                    EmployeeStatus = employeeStatus,
                    ContractStatus = req.ContractStatus,
                    AssignedStatus = assignStat,
                    RefZipcodeId = req.RefZipcodeId,
                    UpdateSeq = 1,
                });

                ReqByCodeObj reqContractStat = new ReqByCodeObj { Code = req.ContractStatus };
                List<RefTaxSchemeObj> empTaxSchemes = await iRefTaxSchemeTrObService.GetRefTaxSchemesByStatus(reqContractStat);

                foreach (var obj in empTaxSchemes)
                {
                    EmpTaxScheme newEmpTaxScheme = new()
                    {
                        EmpItemKey = obj.ItemKey,
                        RefTaxSchemeId = obj.RefTaxSchemeId
                    };
                    emp.EmpTaxSchemes.Add(newEmpTaxScheme);
                }
                try
                {
                    await repository.AddAsync(emp);
                    await repository.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.InnerException.Message ?? ex.Message);
                }
            }
            else
            {
                Employee existingEmployee = await context.Employee.Where(x => x.EmployeeCode == req.EmployeeCode)
                .FirstOrDefaultAsync();

                if (existingEmployee == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_CODE_NOT_FOUND, new[] { req.EmployeeCode });
                }

                Employee existingKTPUser = await context.Employee.Where(x => x.KtpNo == req.KtpNo)
                .FirstOrDefaultAsync();

                if (existingEmployee.KtpNo != req.KtpNo && existingKTPUser != null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DUPL_KTP_USER, new[] { req.KtpNo });
                }

                existingEmployee.EmployeeName = req.EmployeeName;
                existingEmployee.IsMarried = req.IsMarried;
                existingEmployee.KtpNo = req.KtpNo;
                existingEmployee.Gender = req.Gender;
                existingEmployee.JoinDt = req.JoinDt;
                existingEmployee.EmployeePhoneNumber = req.EmployeePhoneNumber;
                existingEmployee.EmployeeAddress = req.EmployeeAddress;

                if (string.IsNullOrEmpty(req.OfficeId.ToString()) == false)
                {
                    existingEmployee.OfficeId = req.OfficeId;
                    existingEmployee.AssignedStatus = "Assigned";
                }

                // Modif the employee families
                List<EmployeeFamily> oldFamilyList = await context.EmployeeFamily.Where(x => x.EmpFamily.EmployeeCode == req.EmployeeCode).ToListAsync();
                foreach (EmployeeFamily oldFamily in oldFamilyList)
                {
                    RefFamilyRelation refFamilyRelation = await context.RefFamilyRelation.Where(x => x.RefFamilyRelationId == oldFamily.RefFamilyRelationId).FirstOrDefaultAsync();
                    if (refFamilyRelation == null)
                    {
                        throw new AdInsCustomException(ExceptionConstant.REF_FAMILY_RELATION_NOT_FOUND, new[] { oldFamily.RefFamilyRelationId.ToString() });
                    }
                }

                context.EmployeeFamily.RemoveRange(oldFamilyList);

                foreach (ReqEmployeeFamilyObj employeFamObj in req.ListEmployeeFamily)
                {
                    ReqByIdObj reqById = new ReqByIdObj()
                    {
                        Id = employeFamObj.RefFamilyRelationId
                    };

                    RefFamilyRelation validateFamRelationId = await context.RefFamilyRelation.Where(x => x.RefFamilyRelationId == reqById.Id).FirstOrDefaultAsync();
                    if (validateFamRelationId == null)
                    {
                        throw new AdInsCustomException(ExceptionConstant.REF_FAMILY_RELATION_NOT_FOUND, new[] { reqById.Id.ToString() });
                    }
                }

                List<ReqEmployeeFamilyObj> listFamily = req.ListEmployeeFamily;
                existingEmployee.EmployeeFamilies = new List<EmployeeFamily>();
                foreach (ReqEmployeeFamilyObj familyObj in listFamily)
                {
                    EmployeeFamily editEmployeeFamily = new EmployeeFamily()
                    {
                        EmployeeId = familyObj.EmployeeId,
                        RefFamilyRelationId = familyObj.RefFamilyRelationId,
                        FamilyName = familyObj.FamilyName,
                        FamilyPhoneNumber = familyObj.FamilyPhoneNumber,
                        FamilyAddress = familyObj.FamilyAddress
                    };

                    existingEmployee.EmployeeFamilies.Add(editEmployeeFamily);
                }

                // Modif Emp Tax Scheme
                if (existingEmployee.ContractStatus != req.ContractStatus)
                {
                    ReqByCodeObj newStatus = new ReqByCodeObj() { Code = req.ContractStatus };
                    List<RefTaxSchemeObj> validateContractStatus = await iRefTaxSchemeTrObService.GetRefTaxSchemesByStatus(newStatus);
                    if (validateContractStatus == null)
                    {
                        throw new AdInsCustomException(ExceptionConstant.INVALID_CONTRACT_STATUS);
                    }

                    existingEmployee.EmpTaxSchemes = new List<EmpTaxScheme>();
                    existingEmployee.ContractStatus = req.ContractStatus;
                    foreach (var item in validateContractStatus)
                    {
                        EmpTaxScheme editEmpTaxScheme = new EmpTaxScheme()
                        {
                            EmployeeId = existingEmployee.EmployeeId,
                            EmpItemKey = item.ItemKey,
                            RefTaxSchemeId = item.RefTaxSchemeId
                        };

                        existingEmployee.EmpTaxSchemes.Add(editEmpTaxScheme);
                    }

                }

                // Add the employee history
                EmployeeHistory prevHistorySeq = await context.EmployeeHistory.Where(x => x.EmpHistory.EmployeeCode == req.EmployeeCode).OrderBy(x => x.UpdateSeq).LastOrDefaultAsync();
                int currentHistorySeq = 0;
                if (prevHistorySeq == null)
                {
                    currentHistorySeq = 1;
                }
                else
                {
                    currentHistorySeq = prevHistorySeq.UpdateSeq + 1;
                }
                EmployeeHistory addEditHistory = new EmployeeHistory()
                {
                    EmployeeId = existingEmployee.EmployeeId,
                    EmployeeName = req.EmployeeName,
                    EmployeeCode = req.EmployeeCode,
                    OfficeId = req.OfficeId,
                    KtpNo = req.KtpNo,
                    Gender = req.Gender.ToUpper(),
                    IsMarried = req.IsMarried,
                    JoinDt = req.JoinDt,
                    EmployeeAddress = req.EmployeeAddress,
                    EmployeePhoneNumber = req.EmployeePhoneNumber,
                    EmployeeStatus = req.EmployeeStatus,
                    ContractStatus = req.ContractStatus,
                    AssignedStatus = req.AssignedStatus,
                    RefZipcodeId = req.RefZipcodeId,
                    UpdateSeq = currentHistorySeq
                };
                existingEmployee.EmployeeHistories.Add(addEditHistory);

                try
                {
                    await repository.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.InnerException.Message ?? ex.Message);
                }
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task ResignEmployee(ReqByCodeObj req)
        {
            if (req == null)
            {
                throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_DATA_EMPTY);
            }

            Employee existingEmployee = await context.Employee.Where(x => x.EmployeeCode == req.Code)
                .FirstOrDefaultAsync();

            if (existingEmployee == null)
            {
                throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_CODE_NOT_FOUND, new[] { req.Code });
            }

            existingEmployee.OfficeId = null;
            existingEmployee.AssignedStatus = "Unassigned";
            existingEmployee.EmployeeStatus = "Inactive";
            

            // Add the employee history
            EmployeeHistory prevHistorySeq = await context.EmployeeHistory.Where(x => x.EmpHistory.EmployeeCode == req.Code).OrderBy(x => x.UpdateSeq).LastOrDefaultAsync();
            int currentHistorySeq = 0;
            if (prevHistorySeq == null)
            {
                currentHistorySeq = 1;
            }
            else
            {
                currentHistorySeq = prevHistorySeq.UpdateSeq + 1;
            }
            EmployeeHistory addEditHistory = new EmployeeHistory()
            {
                EmployeeId = existingEmployee.EmployeeId,
                EmployeeName = existingEmployee.EmployeeName,
                EmployeeCode = existingEmployee.EmployeeCode,
                OfficeId = existingEmployee.OfficeId,
                KtpNo = existingEmployee.KtpNo,
                Gender = existingEmployee.Gender.ToUpper(),
                IsMarried = existingEmployee.IsMarried,
                JoinDt = existingEmployee.JoinDt,
                EmployeeAddress = existingEmployee.EmployeeAddress,
                EmployeePhoneNumber = existingEmployee.EmployeePhoneNumber,
                EmployeeStatus = existingEmployee.EmployeeStatus,
                ContractStatus = existingEmployee.ContractStatus,
                AssignedStatus = existingEmployee.AssignedStatus,
                RefZipcodeId = existingEmployee.RefZipcodeId,
                UpdateSeq = currentHistorySeq
            };
            existingEmployee.EmployeeHistories.Add(addEditHistory);

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }
    }
}

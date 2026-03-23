using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.EmployeeFamily;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.DTO.Response.EmployeeFamily;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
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
        private readonly IRefTaxSchemeTrObService iRefTaxSchemeTrObService;
        private readonly IRefZipCodeTrObService iRefZipCodeTrObService;
        public EmployeeTrService(TemplateContext context,
            Func<BaseDbContext, IRepository> repository,
            IEmployeeTrObService iEmployeeTrObService,
            IRefTaxSchemeTrObService iRefTaxSchemeTrObService,
            IRefZipCodeTrObService iRefZipCodeTrObService,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iEmployeeTrObService = iEmployeeTrObService;
            this.iRefTaxSchemeTrObService = iRefTaxSchemeTrObService;
            this.iRefZipCodeTrObService = iRefZipCodeTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResEmployeeObj> AddEmployee(ReqAddEmployeeObj request)
        {
            ReqByKtpNoObj reqEmployeeByKtpNo = new ReqByKtpNoObj()
            {
                KtpNo = request.KtpNo
            };

            Employee employee = await iEmployeeTrObService.GetEmployeeByKtpNo(reqEmployeeByKtpNo);

            if (employee != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_DUPL, new[] { $"Employee with this KTP Number" });
            }

            if(request.Families == null)
            {
                throw new AdInsCustomException(ExceptionConstant.REQ_FIELD_MISSING, new[] { "Employee families" });
            }

            string generatedEmployeeCode = await GenerateEmployeeCode();
            List<ReqAddEmployeeFamilyObj> listEmployeeFamily = request.Families;

            Employee newEmployee = new Employee()
            {
                EmployeeCode = generatedEmployeeCode,
                EmployeeName = request.EmployeeName,
                KtpNo = request.KtpNo,
                IsMarried = request.IsMarried,
                Gender = request.Gender,
                JoinDt = request.JoinDt,
                EmployeeAddress = request.EmployeeAddress,
                EmployeePhoneNumber = request.EmployeePhoneNumber,
                RefZipCodeId = request.RefZipCodeId,
                ContractStatus = request.ContractStatus,
                EmployeeStatus = "Active",
                AssignedStatus = "Unassigned"
            };

            foreach(ReqAddEmployeeFamilyObj familyObj in listEmployeeFamily)
            {
                EmployeeFamily newFamily = new EmployeeFamily()
                {
                    FamilyName = familyObj.FamilyName,
                    FamilyAddress = familyObj.FamilyAddress,
                    FamilyPhoneNumber = familyObj.FamilyPhoneNumber,
                    RefFamilyRelationId = familyObj.RefFamilyRelationId
                };
                newEmployee.EmployeeFamilies.Add(newFamily);
            }

            ReqByContractStatusObj reqTaxSchemeByContractStatus = new ReqByContractStatusObj()
            {
                ContractStatus = request.ContractStatus
            };
            List<RefTaxScheme> taxSchemes = await iRefTaxSchemeTrObService.GetTaxSchemesByContractStatus(reqTaxSchemeByContractStatus);
            foreach(RefTaxScheme taxScheme in taxSchemes)
            {
                EmpTaxScheme newTaxScheme = new EmpTaxScheme()
                {
                    RefTaxSchemeId = taxScheme.RefTaxSchemeId,
                    EmpItemKey = taxScheme.ItemKey,
                };
                newEmployee.EmpTaxSchemes.Add(newTaxScheme);
            }

            EmployeeHistory newHistory = new EmployeeHistory()
            {
                EmployeeName = newEmployee.EmployeeName,
                EmployeeCode = newEmployee.EmployeeCode,
                KtpNo = newEmployee.KtpNo,
                IsMarried = newEmployee.IsMarried,
                Gender = newEmployee.Gender,
                JoinDt = newEmployee.JoinDt,
                EmployeeAddress = newEmployee.EmployeeAddress,
                EmployeePhoneNumber = newEmployee.EmployeePhoneNumber,
                RefZipCodeId = newEmployee.RefZipCodeId,
                ContractStatus = newEmployee.ContractStatus,
                EmployeeStatus = newEmployee.EmployeeStatus,
                AssignedStatus = newEmployee.AssignedStatus,
                UpdateSeq = 1
            };

            newEmployee.EmployeeHistories.Add(newHistory);

            // TODO: RabbitMQ / Integration Engine stuff

            try
            {
                await repository.AddAsync(newEmployee);
                await repository.SaveChangesAsync();
            } catch(Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }

            ReqByIdObj reqZipCodeById = new ReqByIdObj()
            {
                Id = newEmployee.RefZipCodeId
            };

            RefZipCode zipCode = await iRefZipCodeTrObService.GetZipCodeByRefZipCodeId(reqZipCodeById);

            return new ResEmployeeObj
            {
                EmployeeName = newEmployee.EmployeeName,
                KtpNo = newEmployee.KtpNo,
                IsMarried = newEmployee.IsMarried,
                Gender = newEmployee.Gender,
                JoinDt = newEmployee.JoinDt,
                EmployeeAddress = newEmployee.EmployeeAddress,
                EmployeePhoneNumber = newEmployee.EmployeePhoneNumber,
                ContractStatus = newEmployee.ContractStatus,
                ZipCode = zipCode?.ZipCode,
                Kecamatan = zipCode?.Kecamatan,
                Kelurahan = zipCode?.Kelurahan,
                Kota = zipCode?.Kota,
                Families = newEmployee.EmployeeFamilies.Select(f => new ResEmployeeFamilyObj
                {
                    FamilyName = f.FamilyName,
                    RefFamilyRelationId = f.RefFamilyRelationId,
                    FamilyAddress = f.FamilyAddress,
                    FamilyPhoneNumber = f.FamilyPhoneNumber,
                }).ToList()
            };
        }

        private async Task<string> GenerateEmployeeCode()
        {
            string datePart = DateTime.Now.ToString("yyMMdd");
            string prefix = $"EMP";

            MasterSequence ms = await context.MasterSequence
                .Where(x => x.MasterSeqCode == prefix)
                .FirstOrDefaultAsync();

            int nextSequenceNo;
            if (ms == null)
            {
                nextSequenceNo = 1;
                ms = new MasterSequence
                {
                    SequenceName = prefix,
                    SeqNo = nextSequenceNo,
                    MasterSeqCode = prefix
                };
                await context.AddAsync(ms);
            }
            else
            {
                nextSequenceNo = ms.SeqNo;
            }
            string orderNo = $"{prefix}{datePart}{nextSequenceNo:D4}";
            ms.SeqNo++;
            await repository.SaveChangesAsync();
            return orderNo;
        }
    }
}

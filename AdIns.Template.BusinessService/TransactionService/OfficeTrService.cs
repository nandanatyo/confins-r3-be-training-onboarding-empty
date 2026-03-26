using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Office;
using AdIns.Template.DTO.Response.Office;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static System.Data.Odbc.ODBC32;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class OfficeTrService : BaseService, IOfficeTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IOfficeTrObService iOfficeTrObService;
        private readonly IEmployeeTrObService iEmployeeTrObService;
        private readonly IRefZipCodeTrObService iRefZipCodeTrObService;
        public OfficeTrService(TemplateContext context,
            Func<BaseDbContext, IRepository> repository,
            IOfficeTrObService iOfficeTrObService,
            IEmployeeTrObService iEmployeeTrObService,
            IRefZipCodeTrObService iRefZipCodeTrObService,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iOfficeTrObService = iOfficeTrObService;
            this.iEmployeeTrObService = iEmployeeTrObService;
            this.iRefZipCodeTrObService = iRefZipCodeTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResOfficeObj> AddOffice(ReqAddOfficeObj request)
        {
            ReqByNameObj reqOfficeByName = new() { Name = request.OfficeName };
            ReqByIdObj reqZipCode = new() { Id = request.RefZipCodeId };

            bool isOfficeExist = await iOfficeTrObService.CheckOfficeNameExists(reqOfficeByName);
            if (isOfficeExist)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_DUPL, new[] { "Office" });
            }

            string generatedOfficeCode = await GenerateOfficeCode();
            Office newOffice = new Office()
            {
                OfficeCode = generatedOfficeCode,
                OfficeName = request.OfficeName,
                MainBranch = request.IsMainBranch,
                OfficeParentId = request.IsMainBranch ? null : request.OfficeParentId,
                OfficeAddress = request.OfficeAddress,
                OfficePhoneNumber = request.OfficePhoneNumber,
                RefZipCodeId = request.RefZipCodeId,
                IsActive = true
            };

            try
            {
                await repository.AddAsync(newOffice);
                await repository.SaveChangesAsync();

                List<string> employeeCodes = request.Employees.Select(e => e.EmployeeCode).ToList();
                await ProcessOfficeEmployeesAsync(newOffice.OfficeId, employeeCodes);
                await repository.SaveChangesAsync();

                RefZipCode zipCodeData = await iRefZipCodeTrObService.GetZipCodeByRefZipCodeId(reqZipCode);
                return BuildOfficeResponse(newOffice, zipCodeData, request.Employees);
            } catch(Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }

        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResOfficeObj> EditOffice(ReqEditOfficeObj request)
        {
            ReqByCodeObj reqByCode = new() { Code = request.OfficeCode };
            ReqByIdObj reqZipCode = new() { Id = request.RefZipCodeId };
            Office existingOffice = await iOfficeTrObService.GetOfficeByOfficeCode(reqByCode);

            if(existingOffice == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Office" });
            }

            try
            {
                existingOffice.OfficeName = request.OfficeName;
                existingOffice.OfficeParentId = existingOffice.MainBranch ? null : request.OfficeParentId;
                existingOffice.OfficeAddress = request.OfficeAddress;
                existingOffice.OfficePhoneNumber = request.OfficePhoneNumber;
                existingOffice.RefZipCodeId = request.RefZipCodeId;
                List<string> employeeCodes = request.Employees.Select(e => e.EmployeeCode).ToList();

                await ProcessOfficeEmployeesAsync(existingOffice.OfficeId, employeeCodes);
                await repository.SaveChangesAsync();

                RefZipCode zipCodeData = await iRefZipCodeTrObService.GetZipCodeByRefZipCodeId(reqZipCode);
                return BuildOfficeResponse(existingOffice, zipCodeData, request.Employees);
            } catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }

        private async Task ProcessOfficeEmployeesAsync(long officeId, List<string> requestedEmployeeCodes)
        {
            ReqByListOfCodesObj reqListCodes = new() { Codes = requestedEmployeeCodes };
            ReqByIdObj reqOfficeId = new() { Id = officeId };

            List<Employee> requestedEmployees = await iEmployeeTrObService.GetEmployeesByListOfCodes(reqListCodes);

            if (requestedEmployees.Any())
            {
                if (requestedEmployees.All(e => e.ContractStatus == "Intern"))
                {
                    throw new AdInsCustomException(ExceptionConstant.INVALID_DATA, new[] { "Employee Data" });
                }

                foreach (var emp in requestedEmployees)
                {
                    if (emp.EmployeeStatus != "Active")
                    {
                        throw new AdInsCustomException(ExceptionConstant.INVALID_DATA, new[] { "Employee Status" });
                    }

                    if (emp.OfficeId != null && emp.OfficeId != officeId)
                    {
                        throw new AdInsCustomException(ExceptionConstant.INVALID_DATA, new[] { "Employee Data" });
                    }
                }
            }

            List<Employee> currentEmployees = await iEmployeeTrObService.GetCurrentEmployeesByOfficeId(reqOfficeId);

            var employeesToRemove = currentEmployees.Where(c => !requestedEmployeeCodes.Contains(c.EmployeeCode)).ToList();
            foreach (var emp in employeesToRemove)
            {
                emp.OfficeId = null;
                emp.AssignedStatus = "Unassigned";

                ReqByCodeObj reqCode = new ReqByCodeObj { Code = emp.EmployeeCode };
                int currentMaxSeq = await iEmployeeTrObService.GetMaxHistorySequenceByCode(reqCode);

                emp.EmployeeHistories.Add(new EmployeeHistory
                {
                    EmployeeId = emp.EmployeeId,
                    EmployeeName = emp.EmployeeName,
                    EmployeeCode = emp.EmployeeCode,
                    OfficeId = emp?.OfficeId,
                    KtpNo = emp.KtpNo,
                    IsMarried = emp.IsMarried,
                    Gender = emp.Gender,
                    JoinDt = emp.JoinDt,
                    EmployeeAddress = emp.EmployeeAddress,
                    EmployeePhoneNumber = emp.EmployeePhoneNumber,
                    RefZipCodeId = emp.RefZipCodeId,
                    ContractStatus = emp.ContractStatus,
                    EmployeeStatus = emp.EmployeeStatus,
                    AssignedStatus = emp.AssignedStatus,
                    UpdateSeq = currentMaxSeq + 1
                });
            }

            var currentEmployeeCodes = currentEmployees.Select(e => e.EmployeeCode).ToList();
            var employeesToAdd = requestedEmployees.Where(r => !currentEmployeeCodes.Contains(r.EmployeeCode)).ToList();
            foreach (var emp in employeesToAdd)
            {
                emp.OfficeId = officeId;
                emp.AssignedStatus = "Assigned";

                ReqByCodeObj reqCode = new ReqByCodeObj { Code = emp.EmployeeCode };
                int currentMaxSeq = await iEmployeeTrObService.GetMaxHistorySequenceByCode(reqCode);

                emp.EmployeeHistories.Add(new EmployeeHistory
                {
                    EmployeeId = emp.EmployeeId,
                    EmployeeName = emp.EmployeeName,
                    EmployeeCode = emp.EmployeeCode,
                    OfficeId = emp?.OfficeId,
                    KtpNo = emp.KtpNo,
                    IsMarried = emp.IsMarried,
                    Gender = emp.Gender,
                    JoinDt = emp.JoinDt,
                    EmployeeAddress = emp.EmployeeAddress,
                    EmployeePhoneNumber = emp.EmployeePhoneNumber,
                    RefZipCodeId = emp.RefZipCodeId,
                    ContractStatus = emp.ContractStatus,
                    EmployeeStatus = emp.EmployeeStatus,
                    AssignedStatus = emp.AssignedStatus,
                    UpdateSeq = currentMaxSeq + 1
                });
            }
        }

        private ResOfficeObj BuildOfficeResponse(Office office, RefZipCode zip, List<ReqAddEditEmployeeInOfficeObj> employeesRequest)
        {
            return new ResOfficeObj
            {
                OfficeCode = office.OfficeCode,
                OfficeName = office.OfficeName,
                IsMainBranch = office.MainBranch,
                OfficeParentId = office.OfficeParentId,
                OfficeAddress = office.OfficeAddress,
                OfficePhoneNumber = office.OfficePhoneNumber,
                ZipCode = zip?.ZipCode,
                Kecamatan = zip?.Kecamatan,
                Kelurahan = zip?.Kelurahan,
                Kota = zip?.Kota,
                Employees = employeesRequest?.Select(e => new ReqAddEditEmployeeInOfficeObj
                {
                    EmployeeCode = e.EmployeeCode
                }).ToList() ?? new List<ReqAddEditEmployeeInOfficeObj>()
            };
        }

        private async Task<string> GenerateOfficeCode()
        {
            string datePart = DateTime.Now.ToString("yyMMdd");
            string prefix = $"OFF";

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

using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class EmployeeTrService : BaseService, IEmployeeTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;

        public EmployeeTrService(
            TemplateContext context,
            Func<BaseDbContext, IRepository> repository,
            IHttpContextAccessor accessor,
            IIntegrationService iIntegrationService,

            IConfiguration iConfiguration
        ) : base(accessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iIntegrationService = iIntegrationService;

            this.iConfiguration = iConfiguration;
        }

        // ADD EMPLOYEE
        [Decorate(typeof(TransactionHandler))]
        public async Task<ResEmployeeObj> AddEmployee(ReqAddEmployeeObj req)
        {
            // VALIDATION
            bool isKtpExist = await context.Employee
                .AnyAsync(x => x.KtpNo == req.KtpNo);

            if (isKtpExist)
                throw new AdInsCustomException(ExceptionConstant.DUPLICATE_KTP);

            if (req.Gender != "M" && req.Gender != "F")
                throw new AdInsCustomException(ExceptionConstant.INVALID_GENDER);

            var validContract = new[] { "Intern", "Kontrak", "Tetap" };
            if (!validContract.Contains(req.ContractStatus))
                throw new AdInsCustomException(ExceptionConstant.INVALID_CONTRACT_STATUS);

            if (!req.PhoneNumber.All(char.IsDigit))
                throw new AdInsCustomException(ExceptionConstant.INVALID_PHONE_NUMBER);

            if (!req.KtpNo.All(char.IsDigit))
                throw new AdInsCustomException(ExceptionConstant.INVALID_KTP_FORMAT);

            var zipcodeExist = await context.RefZipcode
                .AnyAsync(x => x.RefZipcodeId == req.RefZipcodeId);

            if (!zipcodeExist)
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, "Zipcode");

            if (req.Families != null && req.Families.Any())
            {
                var relationIds = req.Families
                    .Select(x => x.RefFamilyRelationId)
                    .Distinct()
                    .ToList();

                var relationsExist = await context.RefFamilyRelation
                    .Where(x => relationIds.Contains(x.RefFamilyRelationId))
                    .CountAsync();

                if (relationsExist != relationIds.Count)
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, "Family Relation");
            }

            // INSERT
            string empCode = await GenerateEmployeeCode();

            Employee emp = new Employee
            {
                EmployeeCode = empCode,
                EmployeeName = req.EmployeeName,
                KtpNo = req.KtpNo,
                IsMarried = req.Married,
                Gender = req.Gender,
                JoinDate = req.JoinDate,
                EmployeeAddress = req.Address,
                EmployeePhoneNumber = req.PhoneNumber,
                RefZipcodeId = req.RefZipcodeId,
                ContractStatus = req.ContractStatus,
                EmployeeStatus = "Active",
                AssignedStatus = "Unassigned"
            };

            // SAVE EMPLOYEE FIRST
            await repository.AddAsync(emp);
            await repository.SaveChangesAsync();

            // INSERT TAX SCHEME
            await UpdateEmployeeTaxScheme(emp.EmployeeId, emp.ContractStatus);

            // Insert Family
            if (req.Families != null && req.Families.Any())
            {
                foreach (var f in req.Families)
                {
                    await repository.AddAsync(new EmployeeFamily
                    {
                        EmployeeId = emp.EmployeeId,
                        FamilyName = f.FamilyName,
                        RefFamilyRelationId = f.RefFamilyRelationId,
                        FamilyAddress = f.FamilyAddress,
                        FamilyPhoneNumber = f.FamilyPhoneNumber
                    });
                }
            }

            await InsertEmployeeHistory(emp);
            await repository.SaveChangesAsync();

            ReqAddAttendanceObj reqAttendance = new ReqAddAttendanceObj
            {
                RequestDateTime = req.RequestDateTime,
                EmployeeName = emp.EmployeeName,
                EmployeeNo = emp.EmployeeCode
            };

            await iIntegrationService.SendToRabbitMqDirectForTrxLogging(
                CommonConstant.INTEGRATION_MAPPING_CODE_SEND_ADD_ATTENDANCE_DATA,
                iConfiguration[CommonConstant.ADD_ATTENDANCE_EXCHANGE_NAME], iConfiguration[CommonConstant.SEND_ADD_ATTENDANCE_DATA_ROUTE_KEY],
                new IntegrationRabbitMqHandlerObj()
                {
                    Payload = JsonConvert.SerializeObject(reqAttendance, Formatting.None,
                        new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                        }),
                    IntegrationMapCode = CommonConstant.INTEGRATION_MAPPING_CODE_SEND_ADD_ATTENDANCE_DATA,
                    SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
                    TrxNo = Guid.NewGuid().ToString()
                });

            return await MapToResponse(emp.EmployeeId);
        }

        // EDIT EMPLOYEE
        [Decorate(typeof(TransactionHandler))]
        public async Task<ResEmployeeObj> EditEmployee(ReqEditEmployeeObj req)
        {
            if (req.Gender != "M" && req.Gender != "F")
                throw new AdInsCustomException(ExceptionConstant.INVALID_GENDER);

            var validContract = new[] { "Intern", "Kontrak", "Tetap" };
            if (!validContract.Contains(req.ContractStatus))
                throw new AdInsCustomException(ExceptionConstant.INVALID_CONTRACT_STATUS);

            bool isKtpExist = await context.Employee
                .AnyAsync(x => x.KtpNo == req.KtpNo && x.EmployeeId != req.EmployeeId);

            if (isKtpExist)
                throw new AdInsCustomException(ExceptionConstant.DUPLICATE_KTP);

            var emp = await context.Employee
                .Include(x => x.EmployeeFamilies)
                .FirstOrDefaultAsync(x => x.EmployeeId == req.EmployeeId);

            if (emp == null)
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, "Employee");

            // VALIDATE ZIPCODE
            var zipcodeExist = await context.RefZipcode
                .AnyAsync(x => x.RefZipcodeId == req.RefZipcodeId);

            if (!zipcodeExist)
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, "Zipcode");

            // VALIDATE FAMILY RELATION
            if (req.Families != null && req.Families.Any())
            {
                var relationIds = req.Families
                    .Select(x => x.RefFamilyRelationId)
                    .Distinct()
                    .ToList();

                var relationsExist = await context.RefFamilyRelation
                    .Where(x => relationIds.Contains(x.RefFamilyRelationId))
                    .CountAsync();

                if (relationsExist != relationIds.Count)
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, "Family Relation");
            }

            // CONTRACT CHANGE
            var oldContract = emp.ContractStatus;
            emp.ContractStatus = req.ContractStatus;

            if (oldContract != req.ContractStatus)
            {
                await UpdateEmployeeTaxScheme(emp.EmployeeId, req.ContractStatus);
            }

            // UPDATE EMPLOYEE
            emp.EmployeeName = req.EmployeeName;
            emp.KtpNo = req.KtpNo;
            emp.IsMarried = req.Married;
            emp.Gender = req.Gender;
            emp.JoinDate = req.JoinDate;
            emp.EmployeeAddress = req.Address;
            emp.EmployeePhoneNumber = req.PhoneNumber;
            emp.RefZipcodeId = req.RefZipcodeId;

            // Replace child pattern (Family)
            context.EmployeeFamily.RemoveRange(emp.EmployeeFamilies);

            if (req.Families != null && req.Families.Any())
            {
                foreach (var f in req.Families)
                {
                    emp.EmployeeFamilies.Add(new EmployeeFamily
                    {
                        FamilyName = f.FamilyName,
                        RefFamilyRelationId = f.RefFamilyRelationId,
                        FamilyAddress = f.FamilyAddress,
                        FamilyPhoneNumber = f.FamilyPhoneNumber
                    });
                }
            }

            await InsertEmployeeHistory(emp);
            await repository.SaveChangesAsync();

            return await MapToResponse(emp.EmployeeId);
        }

        // GENERATE EMPLOYEE CODE
        private async Task<string> GenerateEmployeeCode()
        {
            const string prefix = "KNT";
            string todayStr = DateTime.Now.ToString("yyMMdd");
            string masterCode = $"{prefix}{todayStr}";

            var ms = await context.MasterSequence
                .FirstOrDefaultAsync(x =>
                    x.MasterSeqCode == masterCode &&
                    x.SequenceName == "EMPLOYEE");

            int nextSeq;

            if (ms == null)
            {
                nextSeq = 1;

                ms = new MasterSequence
                {
                    MasterSeqCode = masterCode,
                    SequenceName = "EMPLOYEE",
                    SeqNo = nextSeq
                };

                await repository.AddAsync(ms);
            }
            else
            {
                ms.SeqNo += 1;
                nextSeq = ms.SeqNo;
            }

            await repository.SaveChangesAsync();

            return $"{prefix}{todayStr}{nextSeq:D4}";
        }

        // INSERT EMPLOYEE HISTORY
        private async Task InsertEmployeeHistory(Employee emp)
        {
            int seq = await context.EmployeeHistory
                .Where(x => x.EmployeeId == emp.EmployeeId)
                .CountAsync();

            EmployeeHistory history = new EmployeeHistory
            {
                EmployeeId = emp.EmployeeId,
                EmployeeName = emp.EmployeeName,
                EmployeeCode = emp.EmployeeCode,
                OfficeId = emp.OfficeId,
                KtpNo = emp.KtpNo,
                IsMarried = emp.IsMarried,
                Gender = emp.Gender,
                JoinDate = emp.JoinDate,
                EmployeeAddress = emp.EmployeeAddress,
                EmployeePhoneNumber = emp.EmployeePhoneNumber,
                RefZipcodeId = emp.RefZipcodeId,
                ContractStatus = emp.ContractStatus,
                EmployeeStatus = emp.EmployeeStatus,
                AssignedStatus = emp.AssignedStatus,
                UpdateSeq = seq + 1
            };

            await repository.AddAsync(history);
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task ResignEmployee(string employeeNo)
        {
            var emp = await context.Employee
                .FirstOrDefaultAsync(x => x.EmployeeCode == employeeNo);

            if (emp == null)
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, "Employee");

            // Update employee status
            emp.EmployeeStatus = "Inactive";
            emp.AssignedStatus = "Unassigned";
            emp.OfficeId = null;

            // Insert history
            await InsertEmployeeHistory(emp);

            await repository.SaveChangesAsync();
        }

        private async Task UpdateEmployeeTaxScheme(long employeeId, string contractStatus)
        {
            // Delete existing
            var existing = await context.EmpTaxScheme
                .Where(x => x.EmployeeId == employeeId)
                .ToListAsync();

            context.EmpTaxScheme.RemoveRange(existing);

            // Get tax scheme from reference
            var taxRefs = await context.RefTaxScheme
                .Where(x => x.ContractStatus == contractStatus)
                .ToListAsync();

            foreach (var tax in taxRefs)
            {
                await repository.AddAsync(new EmpTaxScheme
                {
                    EmployeeId = employeeId,
                    EmpItemKey = tax.ItemKey,
                    RefTaxSchemeId = tax.RefTaxSchemeId
                });
            }
        }

        // MAP RESPONSE
        private async Task<ResEmployeeObj> MapToResponse(long employeeId)
        {
            var emp = await context.Employee
                .Include(x => x.EmployeeFamilies)
                .Include(x => x.RefZipcodes)
                .FirstOrDefaultAsync(x => x.EmployeeId == employeeId);

            return new ResEmployeeObj
            {
                EmployeeId = emp.EmployeeId,
                EmployeeCode = emp.EmployeeCode,
                EmployeeName = emp.EmployeeName,
                KtpNo = emp.KtpNo,
                Married = emp.IsMarried,
                Gender = emp.Gender,
                JoinDate = emp.JoinDate,
                Address = emp.EmployeeAddress,
                PhoneNumber = emp.EmployeePhoneNumber,

                Zipcode = emp.RefZipcodes?.Zipcode,
                Kecamatan = emp.RefZipcodes?.Kecamatan,
                Kelurahan = emp.RefZipcodes?.Kelurahan,
                Kota = emp.RefZipcodes?.Kota,

                ContractStatus = emp.ContractStatus,
                EmployeeStatus = emp.EmployeeStatus,
                AssignedStatus = emp.AssignedStatus,

                Families = emp.EmployeeFamilies.Select(f => new ResEmployeeFamilyObj
                {
                    FamilyName = f.FamilyName,
                    FamilyAddress = f.FamilyAddress,
                    FamilyPhoneNumber = f.FamilyPhoneNumber,
                    RefFamilyRelationId = f.RefFamilyRelationId
                }).ToList()
            };
        }
    }
}
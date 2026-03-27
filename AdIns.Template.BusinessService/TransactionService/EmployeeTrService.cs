using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.Interface.TransactionService;
using AdIns.Template.Interface.TransactionObjectService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Decor;
using AdIns.Core.Transaction;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DataModel.Entities;
using Microsoft.EntityFrameworkCore;
using AdIns.Template.DTO.Request.EmployeeFamily;
using AdIns.Template.DTO.Request;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.Interface;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using AdIns.Template.DTO.Request.Integration;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Util.Workflow;
using System.Collections;
using AdIns.Template.DTO.Response.Employee;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class EmployeeTrService : BaseService, IEmployeeTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IEmployeeTrObService employeeTrObService;
        private readonly IIntegrationService integrationService;
        private readonly IConfiguration iConfiguration;

        public EmployeeTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository,
            IHttpContextAccessor ContextAncessor, IEmployeeTrObService employeeTrObService,
            IIntegrationService iIntegrationService, IConfiguration iConfiguration
            )
            : base(ContextAncessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.employeeTrObService = employeeTrObService;
            this.integrationService = iIntegrationService;
            this.iConfiguration = iConfiguration;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResEmployeeObj> AddEditEmployee(ReqAddEditEmployeeObj req)
        {
            Employee emp = new Employee();
            if (string.IsNullOrWhiteSpace(req.EmployeeCode))
            {
                Employee existingKtp = await employeeTrObService.GetEmployeeByEmployeeKtpNo(new ReqByCodeObj { Code = req.KtpNo });
                if (existingKtp != null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DUPL_CODE, new[] { "KTP Number already used" });
                }
                if (req.Gender != "M" && req.Gender != "F") {
                    throw new AdInsCustomException(ExceptionConstant.INVALID, new[] { "Gender must be M or F" } );
                }
                var validContract = new[] { "Intern", "Kontrak", "Tetap" };
                if (!validContract.Contains(req.ContractStatus))
                {
                    throw new AdInsCustomException(ExceptionConstant.INVALID, new[] { "Contract Status must be either Intern, Kontrak, or Tetap" });
                }

                emp = new Employee()
                {
                    EmployeeName = req.EmployeeName,
                    AssignedStatus = "Unassigned",
                    ContractStatus = req.ContractStatus,
                    EmployeeAddress = req.Address,
                    EmployeeCode = await generateEmployeeCode(),
                    EmployeePhoneNumber = req.PhoneNumber,
                    EmployeeStatus = "Active",
                    Gender = req.Gender[0],
                    IsMarried = req.IsMarried,
                    JoinDt = req.JoinDate,
                    KtpNo = req.KtpNo,
                    RefZipcodeId = req.ZipcodeId,
                };
                await insertFamiliesIntoEmployee(req, emp);
                await insertTaxSchemeIntoEmployee(req, emp);
                await AddAttendance(new ReqAddAttendanceObj
                {
                    RowVersion = "",
                    RequestDateTime = req.RequestDateTime,
                    EmployeeName = req.EmployeeName,
                    EmployeeNo = emp.EmployeeCode
                });
                await repository.AddAsync(emp);
            }
            else
            {
                emp = await employeeTrObService.GetEmployeeEntByEmployeeCode(new ReqByCodeObj { Code = req.EmployeeCode });
                if(emp == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Employee not found" });
                }
                Employee existingKtp = await employeeTrObService.GetEmployeeByEmployeeKtpNo(new ReqByCodeObj { Code = req.KtpNo });
                if (existingKtp != null && existingKtp.EmployeeId != emp.EmployeeId)
                {
                    throw new AdInsCustomException(ExceptionConstant.DUPL_CODE, new[] { "KTP Number already used" });
                }
                emp.EmployeeName = req.EmployeeName;
                emp.ContractStatus = req.ContractStatus;
                emp.EmployeeAddress = req.Address;
                emp.EmployeePhoneNumber = req.PhoneNumber;
                emp.Gender = req.Gender[0];
                emp.IsMarried = req.IsMarried;
                emp.JoinDt = req.JoinDate;
                emp.KtpNo = req.KtpNo;
                List<object> oldFamilies = emp.Employee_EmployeeFamilies.Cast<object>().ToList();
                repository.RemoveRange(oldFamilies);
                emp.Employee_EmployeeFamilies.Clear();
                await insertFamiliesIntoEmployee(req, emp);
                List<object> oldSchemes = emp.Employee_EmpTaxSchemes.Cast<object>().ToList();
                repository.RemoveRange(oldSchemes);
                emp.Employee_EmpTaxSchemes.Clear();
                await insertTaxSchemeIntoEmployee(req, emp);
            }
            int lastSeq = await context.EmployeeHistory.Where(x => x.EmployeeCode == req.EmployeeCode)
                    .AsNoTracking().MaxAsync(x => (int?)x.UpdateSeq) ?? 0;
            emp.Employee_EmployeeHistories.Add(new EmployeeHistory
            {
                EmployeeName = req.EmployeeName,
                AssignedStatus = emp.AssignedStatus,
                ContractStatus = req.ContractStatus,
                EmployeeAddress = req.Address,
                EmployeeCode = emp.EmployeeCode,
                EmployeePhoneNumber = req.PhoneNumber,
                EmployeeStatus = emp.EmployeeStatus,
                Gender = req.Gender[0],
                IsMarried = req.IsMarried,
                JoinDt = req.JoinDate,
                KtpNo = req.KtpNo,
                RefZipcodeId = req.ZipcodeId,
                UpdateSeq = lastSeq + 1
            });
            try
            {
                await repository.SaveChangesAsync();
                return new ResEmployeeObj
                {
                    EmployeeCode = emp.EmployeeCode,
                    EmployeeName = emp.EmployeeName,
                    Address = emp.EmployeeAddress,
                    ContractStatus = emp.ContractStatus,
                    IsMarried = emp.IsMarried,
                    Gender = emp.Gender.ToString(),
                    JoinDate = emp.JoinDt,
                    ZipcodeId = emp.RefZipcodeId,
                    Zipcode = "",
                    Kecamatan = "",
                    Kota = "",
                    Kelurahan = "",
                    KtpNumber = emp.KtpNo,
                    PhoneNumber = emp.EmployeePhoneNumber,
                    AssignedStatus = emp.AssignedStatus,
                    EmployeeStatus = emp.EmployeeStatus,
                    FamilyInformationList = new List<DTO.Response.EmployeeFamily.EmployeeFamilyObj>()
                };
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private async Task insertFamiliesIntoEmployee(ReqAddEditEmployeeObj req, Employee emp)
        {
            if (req.FamilyInformationList != null && req.FamilyInformationList.Any())
            {
                foreach (ReqEmployeeFamilyObj familyInformation in req.FamilyInformationList)
                {
                    emp.Employee_EmployeeFamilies.Add(new EmployeeFamily
                    {
                        FamilyAddress = familyInformation.FamilyAddress,
                        FamilyName = familyInformation.FamilyName,
                        FamilyPhoneNumber = familyInformation.PhoneNumber,
                        RefFamilyRelationId = familyInformation.FamilyRelationId
                    });
                }
            }
        }

        private async Task insertTaxSchemeIntoEmployee(ReqAddEditEmployeeObj req, Employee emp)
        {
            List<RefTaxScheme> refSchemes = await context.RefTaxScheme.Where(x => x.ContractStatus == req.ContractStatus).ToListAsync();
            foreach (RefTaxScheme scheme in refSchemes)
            {
                emp.Employee_EmpTaxSchemes.Add(new EmpTaxScheme
                {
                    EmpItemKey = scheme.ItemKey,
                    RefTaxSchemeId = scheme.RefTaxSchemeId,

                });
            }
        }

        private async Task<string> generateEmployeeCode()
        {
            string todayString = DateTime.Now.ToString("yyMMdd");
            string seqCode = "EMP";
            MasterSequence seq = await context.MasterSequence.Where(x => x.MasterSequenceCode == seqCode).FirstOrDefaultAsync();
            int sequenceNo = 0;
            if (seq == null)
            {
                sequenceNo = 1;
                seq = new MasterSequence
                {
                    SequenceName = "Employee",
                    SeqNo = 1,
                    MasterSequenceCode = seqCode
                };
                await context.AddAsync(seq);
            }
            else
            {
                sequenceNo = seq.SeqNo;
            }
            string code = $"{seqCode}{todayString}{sequenceNo.ToString().PadLeft(4, '0')}";
            seq.SeqNo += 1;
            try
            {
                await repository.SaveChangesAsync();
                return code;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task AddAttendance(ReqAddAttendanceObj req)
        {
            Console.WriteLine(req.EmployeeNo);
            await integrationService.SendToRabbitMqDirectForTrxLogging(
                    CommonConstant.INTEGRATION_MAPPING_CODE_ADD_ATTENDANCE,
                    iConfiguration[CommonConstant.ADD_ATTENDANCE_EXCHANGE_NAME],
                    iConfiguration[CommonConstant.ADD_ATTENDANCE_ROUTE_KEY],
                    new IntegrationRabbitMqHandlerObj()
                    {
                        Payload = JsonConvert.SerializeObject(req, Formatting.None,
                            new JsonSerializerSettings()
                            {
                                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                            }),
                        IntegrationMapCode = CommonConstant.INTEGRATION_MAPPING_CODE_ADD_ATTENDANCE,
                        SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
                        TrxNo = Guid.NewGuid().ToString() + "-KABOBS"
                    }); ;
        }


        [Decorate(typeof(TransactionHandler))]
        public async Task Resign(ReqByCodeObj req)
        {
            Employee emp = await employeeTrObService.GetEmployeeEntByEmployeeCode(new ReqByCodeObj { Code = req.Code });
            if (emp == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Employee not found" });
            }
            emp.EmployeeStatus = "Inactive";
            emp.AssignedStatus = "Unassigned";
            emp.OfficeId = null;
            int lastSeq = await context.EmployeeHistory.Where(x => x.EmployeeCode == req.Code)
                    .AsNoTracking().MaxAsync(x => (int?)x.UpdateSeq) ?? 0;
            emp.Employee_EmployeeHistories.Add(new EmployeeHistory
            {
                EmployeeName = emp.EmployeeName,
                AssignedStatus = emp.AssignedStatus,
                ContractStatus = emp.ContractStatus,
                EmployeeAddress = emp.EmployeeAddress,
                EmployeeCode = emp.EmployeeCode,
                EmployeePhoneNumber = emp.EmployeePhoneNumber,
                EmployeeStatus = emp.EmployeeStatus,
                Gender = emp.Gender,
                IsMarried = emp.IsMarried,
                JoinDt = emp.JoinDt,
                KtpNo = emp.KtpNo,
                OfficeId = null,
                RefZipcodeId = emp.RefZipcodeId,
                UpdateSeq = lastSeq + 1
            });
            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}

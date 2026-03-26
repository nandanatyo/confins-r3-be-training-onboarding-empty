using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService.Employee
{
    public class EmployeeTrService : BaseService, IEmployeeTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;
        private readonly NewWorkflowService iNewWorkflowService;

        public EmployeeTrService(TemplateContext context, 
            IHttpContextAccessor iHttpContextAccessor,
            IIntegrationService iIntegrationService,
            IConfiguration iConfiguration,
            NewWorkflowService iNewWorkflowService,
            Func<BaseDbContext, IRepository> repository) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iIntegrationService = iIntegrationService;
            this.iConfiguration = iConfiguration;
            this.iNewWorkflowService = iNewWorkflowService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditEmployee(ReqAddEditEmployeeObj req)
        {
            AdIns.Template.DataModel.Entities.Employee emp;
            bool isAdd = req.EmployeeId == 0;

            if (!isAdd)
            {
                // ===== EDIT MODE =====
                emp = await context.Employee
                    .Include(x => x.Employee_EmployeeFamilies)
                    .Include(x => x.Employee_EmpTaxSchemes)
                    .FirstOrDefaultAsync(x => x.EmployeeId == req.EmployeeId);

                if (emp == null) throw new Exception("Employee not found");

                // Hapus family lama
                context.EmployeeFamily.RemoveRange(emp.Employee_EmployeeFamilies);

                // Update TaxScheme jika ContractStatus berubah
                if (emp.ContractStatus != req.ContractStatus)
                {
                    context.EmpTaxScheme.RemoveRange(emp.Employee_EmpTaxSchemes);

                    var refTaxSchemes = await context.RefTaxScheme
                        .Where(x => x.ContractStatus == req.ContractStatus)
                        .ToListAsync();

                    foreach (var rts in refTaxSchemes)
                    {
                        emp.Employee_EmpTaxSchemes.Add(new EmpTaxScheme
                        {
                            EmpItemKey = rts.ItemKey,
                            RefTaxSchemeId = rts.RefTaxSchemeId
                        });
                    }
                }
            }
            else
            {
                // ===== ADD MODE =====
                emp = new AdIns.Template.DataModel.Entities.Employee();
                emp.EmployeeCode = await GenerateEmployeeCode();
                emp.EmployeeStatus = "Active";
                emp.AssignedStatus = "Unassigned";
                await repository.AddAsync(emp);

                var refTaxSchemes = await context.RefTaxScheme
                    .Where(x => x.ContractStatus == req.ContractStatus)
                    .ToListAsync();

                foreach (var rts in refTaxSchemes)
                {
                    emp.Employee_EmpTaxSchemes.Add(new EmpTaxScheme
                    {
                        EmpItemKey = rts.ItemKey,
                        RefTaxSchemeId = rts.RefTaxSchemeId
                    });
                }
            }

            // ===== MAPPING FIELD UTAMA =====
            emp.EmployeeName = req.EmployeeName;
            emp.KtpNo = req.KtpNo;
            emp.IsMarried = req.IsMarried;
            emp.Gender = req.Gender;
            emp.JoinDt = req.JoinDt;
            emp.EmployeeAddress = req.EmployeeAddress;
            emp.EmployeePhoneNumber = req.EmployeePhoneNumber;
            emp.RefZipcodeId = req.RefZipcodeId;
            emp.ContractStatus = req.ContractStatus;

            // ===== SAVE EMPLOYEE + TAXSCHEME DULU =====
            try
            {
                await repository.SaveChangesAsync();
            }
            catch (DbUpdateException dbEx)
            {
                throw new Exception($"Database Error: {dbEx.InnerException?.Message ?? dbEx.Message}");
            }

            // ===== INSERT FAMILY — pakai repository.AddAsync langsung =====
            // TIDAK menggunakan emp.Employee_EmployeeFamilies.Add()
            // karena setelah SaveChanges pertama, navigation property tidak di-track lagi
            if (req.FamilyList != null && req.FamilyList.Count > 0)
            {
                foreach (var f in req.FamilyList)
                {
                    var family = new EmployeeFamily
                    {
                        EmployeeId = emp.EmployeeId,  // FK eksplisit
                        FamilyName = f.FamilyName,
                        RefFamilyRelationId = f.RefFamilyRelationId,
                        FamilyAddress = f.FamilyAddress,
                        FamilyPhoneNumber = f.FamilyPhoneNumber
                    };
                    await repository.AddAsync(family);
                }
            }

            // ===== INSERT EMPLOYEE HISTORY =====
            var lastSeq = await context.EmployeeHistory
                .Where(h => h.EmployeeId == emp.EmployeeId)
                .Select(h => (int?)h.UpdateSeq)
                .MaxAsync();

            var history = new EmployeeHistory
            {
                EmployeeId = emp.EmployeeId,
                EmployeeName = emp.EmployeeName,
                EmployeeCode = emp.EmployeeCode,
                OfficeId = emp.OfficeId ?? 0,
                KtpNo = emp.KtpNo,
                Gender = emp.Gender,
                IsMarried = emp.IsMarried,
                JoinDt = emp.JoinDt,
                EmployeeAddress = emp.EmployeeAddress,
                EmployeePhoneNumber = emp.EmployeePhoneNumber,
                RefZipcodeId = emp.RefZipcodeId,
                ContractStatus = emp.ContractStatus,
                EmployeeStatus = emp.EmployeeStatus,
                AssignedStatus = emp.AssignedStatus,
                UpdateSeq = (lastSeq ?? 0) + 1
            };
            await repository.AddAsync(history);

            // ===== SAVE FAMILY + HISTORY =====
            try
            {
                await repository.SaveChangesAsync();
            }
            catch (DbUpdateException dbEx)
            {
                throw new Exception($"Database Error: {dbEx.InnerException?.Message ?? dbEx.Message}");
            }
            catch (Exception ex)
            {
                throw new Exception($"General Error: {ex.InnerException?.Message ?? ex.Message}");
            }

            if (isAdd)
            {
                ReqAddAttendanceObj reqAttendance = new ReqAddAttendanceObj
                {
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
            }
        }

        private async Task<string> GenerateEmployeeCode()
        {
            var today = DateTime.Now.ToString("yyMMdd");
            var seq = await context.MasterSequence
                .FirstOrDefaultAsync(x => x.MasterSequenceCode == "EMPLOYEE");
            if (seq == null) throw new Exception("Sequence EMPLOYEE tidak ditemukan di database");
            seq.SeqNo += 1;
            return $"EMP{today}{seq.SeqNo.ToString().PadLeft(4, '0')}";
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
            var lastSeq = await context.EmployeeHistory
        .Where(h => h.EmployeeId == emp.EmployeeId)
        .Select(h => (int?)h.UpdateSeq)
        .MaxAsync();

            var history = new EmployeeHistory
            {
                EmployeeId = emp.EmployeeId,
                EmployeeName = emp.EmployeeName,
                EmployeeCode = emp.EmployeeCode,
                OfficeId = emp.OfficeId ?? 0,
                KtpNo = emp.KtpNo,
                Gender = emp.Gender,
                IsMarried = emp.IsMarried,
                JoinDt = emp.JoinDt,
                EmployeeAddress = emp.EmployeeAddress,
                EmployeePhoneNumber = emp.EmployeePhoneNumber,
                RefZipcodeId = emp.RefZipcodeId,
                ContractStatus = emp.ContractStatus,
                EmployeeStatus = emp.EmployeeStatus,
                AssignedStatus = emp.AssignedStatus,
                UpdateSeq = (lastSeq ?? 0) + 1
            };

            await repository.AddAsync(history);

            await repository.SaveChangesAsync();
        }
    }
}
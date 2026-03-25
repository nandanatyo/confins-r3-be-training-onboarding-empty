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
using AdIns.Template.DTO.Request.EmployeeHistory;
using AdIns.Template.DTO.Request.Office;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DTO.Request;
using AdIns.Template.DTO.Response.Office;
using AdIns.Template.DTO.Response.Employee;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class OfficeTrService : BaseService, IOfficeTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IOfficeTrObService officeTrObService;
        private readonly IEmployeeTrObService employeeTrObService;

        public OfficeTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository,
            IHttpContextAccessor ContextAncessor, IOfficeTrObService officeTrObService,
            IEmployeeTrObService employeeTrObService)
            : base(ContextAncessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.officeTrObService = officeTrObService;
            this.employeeTrObService = employeeTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResOfficeObj> AddEditOffice(ReqAddEditOfficeObj req)
        {
            Office off = new Office();
            string offCode = "";
            if (string.IsNullOrWhiteSpace(req.OfficeCode))
            {
                List<Employee> pendingEmployees = new List<Employee>();
                await validateEmployeeInformation(req, false, pendingEmployees);
                offCode = await generateOfficeCode();
                off = new Office()
                {
                    IsActive = true,
                    OfficeAddress = req.Address,
                    MainBranch = req.MainBranch,
                    OfficeCode = offCode,
                    OfficeName = req.OfficeName,
                    OfficeParentId = req.OfficeParentId,
                    OfficePhoneNumber = req.PhoneNumber,
                    RefZipcodeId = req.ZipcodeId
                };
                foreach (Employee emp in pendingEmployees)
                {
                    emp.AssignedStatus = "Assigned";
                    int lastSeq = await context.EmployeeHistory.Where(x => x.EmployeeCode == emp.EmployeeCode)
                        .AsNoTracking().MaxAsync(x => (int?)x.UpdateSeq) ?? 0;
                    emp.Employee_EmployeeHistories.Add(new EmployeeHistory
                    {
                        EmployeeName = emp.EmployeeName,
                        AssignedStatus = "Assigned",
                        ContractStatus = emp.ContractStatus,
                        EmployeeAddress = emp.EmployeeAddress,
                        EmployeeCode = emp.EmployeeCode,
                        EmployeePhoneNumber = emp.EmployeePhoneNumber,
                        EmployeeStatus = emp.EmployeeStatus,
                        Gender = emp.Gender,
                        IsMarried = emp.IsMarried,
                        JoinDt = emp.JoinDt,
                        KtpNo = emp.KtpNo,
                        RefZipcodeId = emp.RefZipcodeId,
                        UpdateSeq = lastSeq + 1
                    });
                    off.Office_Employees.Add(emp);
                };
                await repository.AddAsync(off);
            }
            else
            {
                List<Employee> newEmployees = new List<Employee>();
                await validateEmployeeInformation(req, true, newEmployees);
                off = await officeTrObService.GetOfficeEntByOfficeCode(new ReqByCodeObj { Code = req.OfficeCode });
                if (off == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Office not found" });
                }
                off.OfficeName = req.OfficeName;
                off.MainBranch = req.MainBranch;
                if (req.MainBranch == true)
                {
                    off.OfficeParentId = null;
                }
                off.OfficeAddress = req.Address;
                off.OfficePhoneNumber = req.PhoneNumber;
                off.RefZipcodeId = req.ZipcodeId;
                List<Employee> existingEmployees = off.Office_Employees.ToList();
                var newEmployeeCodes = newEmployees.Select(x => x.EmployeeCode).ToHashSet();
                var existingEmployeeCodes = existingEmployees.Select(x => x.EmployeeCode).ToHashSet();
                foreach (var oldEmp in existingEmployees)
                {
                    if (!newEmployeeCodes.Contains(oldEmp.EmployeeCode))
                    {
                        oldEmp.AssignedStatus = "Unassigned";
                        oldEmp.OfficeId = null;
                        int lastSeq = await context.EmployeeHistory.Where(x => x.EmployeeCode == oldEmp.EmployeeCode)
                        .AsNoTracking().MaxAsync(x => (int?)x.UpdateSeq) ?? 0;
                        oldEmp.Employee_EmployeeHistories.Add(new EmployeeHistory
                        {
                            EmployeeName = oldEmp.EmployeeName,
                            OfficeId = null, 
                            AssignedStatus = "Unassigned",
                            ContractStatus = oldEmp.ContractStatus,
                            EmployeeAddress = oldEmp.EmployeeAddress,
                            EmployeeCode = oldEmp.EmployeeCode,
                            EmployeePhoneNumber = oldEmp.EmployeePhoneNumber,
                            EmployeeStatus = oldEmp.EmployeeStatus,
                            Gender = oldEmp.Gender,
                            IsMarried = oldEmp.IsMarried,
                            JoinDt = oldEmp.JoinDt,
                            KtpNo = oldEmp.KtpNo,
                            RefZipcodeId = oldEmp.RefZipcodeId,
                            UpdateSeq = lastSeq + 1
                        });
                    }
                }
                foreach (var emp in newEmployees)
                {
                    if (!existingEmployeeCodes.Contains(emp.EmployeeCode))
                    {
                        emp.AssignedStatus = "Assigned";
                        emp.OfficeId = off.OfficeId;
                        int lastSeq = await context.EmployeeHistory.Where(x => x.EmployeeCode == emp.EmployeeCode)
                        .AsNoTracking().MaxAsync(x => (int?)x.UpdateSeq) ?? 0;
                        emp.Employee_EmployeeHistories.Add(new EmployeeHistory
                        {
                            EmployeeName = emp.EmployeeName,
                            AssignedStatus = "Assigned",
                            ContractStatus = emp.ContractStatus,
                            OfficeId = off.OfficeId,
                            EmployeeAddress = emp.EmployeeAddress,
                            EmployeeCode = emp.EmployeeCode,
                            EmployeePhoneNumber = emp.EmployeePhoneNumber,
                            EmployeeStatus = emp.EmployeeStatus,
                            Gender = emp.Gender,
                            IsMarried = emp.IsMarried,
                            JoinDt = emp.JoinDt,
                            KtpNo = emp.KtpNo,
                            RefZipcodeId = emp.RefZipcodeId,
                            UpdateSeq = lastSeq + 1
                        });
                        off.Office_Employees.Add(emp);
                    }
                }
            }
            try
            {
                await repository.SaveChangesAsync();
                return new ResOfficeObj
                {
                    Address = off.OfficeAddress,
                    MainBranch = off.MainBranch,
                    OfficeCode = offCode,
                    OfficeName = off.OfficeName,
                    OfficeParentId = off.OfficeParentId,
                    PhoneNumber = off.OfficePhoneNumber,
                    ZipcodeId = off.RefZipcodeId,
                    ListEmployeeInformationObj = new List<EmployeeInformationObj>()
                };
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private async Task<string> generateOfficeCode()
        {
            string todayString = DateTime.Now.ToString("yyMMdd");
            string seqCode = "OFF";
            MasterSequence seq = await context.MasterSequence.Where(x => x.MasterSequenceCode == seqCode).FirstOrDefaultAsync();
            int sequenceNo = 0;
            if (seq == null)
            {
                sequenceNo = 1;
                seq = new MasterSequence
                {
                    SequenceName = "Office",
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
            catch(Exception ex)
            {
                throw;
            }
        }
    
        private async Task validateEmployeeInformation(ReqAddEditOfficeObj req, bool isEdit, List<Employee> list)
        {
            if (req.ListOfficeEmployeeObj.Any())
            {
                bool allMagang = true;
                List<Employee> tempList = new();
                foreach (AddEmployeeToOfficeObj obj in req.ListOfficeEmployeeObj)
                {
                    Employee targetEmp = await employeeTrObService.GetEmployeeEntByEmployeeCode(new ReqByCodeObj
                    {
                        Code = obj.EmployeeCode
                    });
                    if(targetEmp == null)
                    {
                        throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Employee not found" });
                    }
                    if (targetEmp.EmployeeStatus != "Active")
                    {
                        throw new AdInsCustomException(ExceptionConstant.INVALID, new[] { "Employee is not active" });
                    }
                    if (targetEmp.OfficeId != null)
                    {
                        Office refOffice = await officeTrObService.GetOfficeEntByOfficeId(new ReqByIdObj { Id = (long)targetEmp.OfficeId });
                        if (!isEdit || targetEmp.OfficeId != refOffice.OfficeId)
                        {
                                throw new AdInsCustomException(ExceptionConstant.INVALID, new[] { "Employee already assigned at another office" });
                        }
                    }
                    if(targetEmp.ContractStatus != "Intern")
                    {
                        allMagang = false;
                    }
                    tempList.Add(targetEmp);
                }
                if (allMagang) throw new AdInsCustomException(ExceptionConstant.INVALID, new[] { "Employee cannot be all intern" });
                list.AddRange(tempList);
            }
        }
    }
}

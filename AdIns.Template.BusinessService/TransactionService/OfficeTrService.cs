using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.License.Models;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Req.Office;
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
    public class OfficeTrService : BaseService, IOfficeTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IOfficeTrObService iOfficeTrObService;
        private readonly IEmployeeTrObService iEmployeeTrObService;

        public OfficeTrService(TemplateContext context, IHttpContextAccessor accessor,
            Func<BaseDbContext, IRepository> repository,
            IOfficeTrObService iOfficeTrObService, 
            IEmployeeTrObService iEmployeeTrObService) 
            : base(accessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iOfficeTrObService = iOfficeTrObService;
            this.iEmployeeTrObService = iEmployeeTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Office> AddOffice(ReqAddOfficeObj req)
        {
            if (req.MainBranch && req.OfficeParentId != null)
            {
                throw new Exception("Main branch must not have a parent.");
            }

            if (!req.MainBranch && req.OfficeParentId == null)
            {
                throw new Exception("Office parent is required for non-main branches.");
            }

            string officeCodeNo = await GenerateOfficeCode();

            Office newOffice = new Office()
            {
                OfficeCode = officeCodeNo,
                OfficeName = req.OfficeName,
                MainBranch = req.MainBranch,
                OfficeParentId = req.MainBranch ? null : req.OfficeParentId,
                OfficeAddress = req.OfficeAddress,
                OfficePhoneNumber = req.OfficePhoneNumber,
                RefZipCodeId = req.RefZipcodeId,
                IsActive = true
            };


            List<ReqOfficeEmployeeObj> listEmployee = req.Employees;

            if (listEmployee != null && listEmployee.Any())
            {
                bool allIntern = true;

                foreach (ReqOfficeEmployeeObj empReq in listEmployee)
                {
                    Employee emp = await iEmployeeTrObService.GetEmployeeById(new ReqByIdObj { Id = empReq.EmployeeId });

                    if (emp == null)
                    {
                        throw new Exception ("Employee not found." );
                    }

                    if (emp.EmployeeStatus != CommonConstant.ACTIVE)
                    {
                        throw new Exception ("Employee must be active.");
                    }

                    if (emp.AssignedStatus == CommonConstant.ASSIGNED)
                    {
                        throw new Exception("Employee is already assigned to another office.");
                    }

                    if (emp.ContractStatus != CommonConstant.CONTRACT_INTERN)
                    {
                        allIntern = false;
                    }

                    newOffice.Employees.Add(emp);
                    emp.AssignedStatus = CommonConstant.ASSIGNED;

                }

                if (allIntern)
                {
                    throw new Exception("All employees cannot be interns.");
                }
            }

            try
            {
                await repository.AddAsync(newOffice);
                await repository.SaveChangesAsync();

                return newOffice;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }

        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Office> EditOffice(ReqEditOfficeObj req)
        {
            Office office = await iOfficeTrObService.GetOfficeByCode(new ReqByCodeObj { Code = req.OfficeCode});

            if (office == null)
            {
                throw new Exception("Office not found.");
            }
            if (req.MainBranch && req.OfficeParentId != null)
            {
                throw new Exception("Main branch must not have a parent.");
            }

            if (!req.MainBranch && req.OfficeParentId == null)
            {
                throw new Exception("Office parent is required for non-main branches.");
            }

            if (!req.MainBranch && req.OfficeParentId == office.OfficeId)
            {
                throw new Exception("Office cannot be its own parent.");
            }

            office.OfficeName = req.OfficeName;
            office.MainBranch = req.MainBranch;
            office.OfficeParentId = req.MainBranch ? null : req.OfficeParentId;
            office.OfficeAddress = req.OfficeAddress;
            office.OfficePhoneNumber = req.OfficePhoneNumber;
            office.RefZipCodeId = req.RefZipcodeId;

            List<Employee> existingEmployees = office.Employees.ToList();
            List<long> reqEmployeeIds = req.Employees?.Select(e => e.EmployeeId).ToList() ?? new List<long>();

            foreach (Employee emp in existingEmployees)
            {
                if (!reqEmployeeIds.Contains(emp.EmployeeId))
                {
                    emp.OfficeId = null;
                    emp.AssignedStatus = CommonConstant.UNASSIGNED;
                    emp.EmployeeStatus = CommonConstant.INACTIVE;
                }
            }

            bool allIntern = true;

            foreach (ReqOfficeEmployeeObj empReq in req.Employees ?? new List<ReqOfficeEmployeeObj>())
            {
                Employee emp = await iEmployeeTrObService.GetEmployeeById(new ReqByIdObj { Id = empReq.EmployeeId});

                if (emp == null)
                {
                    throw new Exception("Employee not found.");
                }

                if (emp.EmployeeStatus != CommonConstant.ACTIVE)
                {
                    throw new Exception("Employee must be active.");
                }

                if (emp.AssignedStatus == CommonConstant.ASSIGNED && emp.OfficeId != office.OfficeId)
                {
                    throw new Exception("Employee is already assigned to another office.");
                }

                if (emp.ContractStatus != CommonConstant.CONTRACT_INTERN)
                {
                    allIntern = false;
                }

                if (emp.OfficeId != office.OfficeId)
                {
                    emp.OfficeId = office.OfficeId;
                    emp.AssignedStatus = CommonConstant.ASSIGNED;
                }
            }

            if (reqEmployeeIds.Any() && allIntern)
            {
                throw new Exception("All employees cannot be interns.");
            }

            try
            {
                await repository.SaveChangesAsync();
                return office;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<string> GenerateOfficeCode()
        {
            try
            {
                string prefix = CommonConstant.OFFICE_PREFIX;
                string today = DateTime.Now.ToString("yyMMdd");

                MasterSequence ms = await context.MasterSequence
                    .FirstOrDefaultAsync(x => x.SequenceName == CommonConstant.OFFICE_SEQUENCE_NAME);

                int nextSeq;

                if (ms == null)
                {
                    nextSeq = 1;

                    ms = new MasterSequence
                    {
                        SequenceName = CommonConstant.OFFICE_SEQUENCE_NAME,
                        MasterSeqCode = today,
                        SeqNo = nextSeq
                    };

                    await repository.AddAsync(ms);
                }
                else
                {
                    if (ms.MasterSeqCode != today)
                    {
                        ms.MasterSeqCode = today;
                        ms.SeqNo = 1;
                        nextSeq = 1;
                    }
                    else
                    {
                        ms.SeqNo += 1;
                        nextSeq = ms.SeqNo;
                    }
                }

                await repository.SaveChangesAsync();

                return $"{prefix}{today}{nextSeq:D4}";
            }
            catch (Exception ex)
            {
                var inner = ex;
                while (inner.InnerException != null)
                    inner = inner.InnerException;

                throw new Exception($"[GenerateOfficeCode ERROR] {inner.Message}", ex);
            }
        }
    }
}

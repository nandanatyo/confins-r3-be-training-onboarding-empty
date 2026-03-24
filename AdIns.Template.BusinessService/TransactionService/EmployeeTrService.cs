using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Req.Employee;
using AdIns.Template.DTO.Req.EmployeeFamily;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Http;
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
        public EmployeeTrService(TemplateContext context,
            IHttpContextAccessor accessor,
            Func<BaseDbContext, IRepository> repository,
            IEmployeeTrObService iEmployeeTrObService)
            : base(accessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iEmployeeTrObService = iEmployeeTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Employee> AddEmployeeAndEmployeeFamily(ReqAddEmployeeAndListEmployeeFamilyObj req)
        {
            Employee existingEmployee = await iEmployeeTrObService.GetEmployeeByKtpNo(new ReqByCodeObj { Code = req.KtpNo });

            if (existingEmployee != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_CODE, new[] { "KTP Number already exists" });
            }

            Employee newEmployee = new Employee
            {
                EmployeeName = req.EmployeeName,
                KtpNo = req.KtpNo,
                IsMarried = req.IsMarried,
                Gender = req.Gender,
                JoinDt = req.JoinDate,
                EmployeeAddress = req.EmployeeAddress,
                EmployeePhoneNumber = req.EmployeePhoneNumber,
                RefZipCodeId = req.RefZipcodeId,
                ContractStatus = req.ContractStatus,
            };

            List<ReqEmployeeFamilyObj> listReq = req.ListEmployeeFamily;

            if (req.ListEmployeeFamily != null && req.ListEmployeeFamily.Any())
            {
                foreach (ReqEmployeeFamilyObj fam in listReq)
                {
                    EmployeeFamily newFamily = new EmployeeFamily
                    {
                        FamilyName = fam.FamilyName,
                        RefFamilyRelationId = fam.RefFamilyRelationId,
                        FamilyAddress = fam.FamilyAddress,
                        FamilyPhoneNumber = fam.FamilyPhoneNumber,
                    };

                    newEmployee.EmployeeFamilies.Add(newFamily);
                }
            }

            try
            {
                await repository.AddAsync(newEmployee);
                await repository.SaveChangesAsync();

                return newEmployee;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }

        }
    }
}

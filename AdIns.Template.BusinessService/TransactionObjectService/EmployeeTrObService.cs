using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.DTO.Response.EmployeeFamily;
using AdIns.Template.DTO.Response.RefFamilyRelation;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class EmployeeTrObService : BaseService, IEmployeeTrObService
    {
        private readonly TemplateContext context;

        public EmployeeTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResEmployeeObj> GetEmployeeByEmployeeCode(ReqByCodeObj req)
        {
            ResEmployeeObj res = await (
                from e in context.Employee
                join rz in context.RefZipcode on e.RefZipcodeId equals rz.RefZipcodeId
                join ot in context.Office on e.OfficeId equals ot.OfficeId into tempOffice
                from o in tempOffice.DefaultIfEmpty()
                where e.EmployeeCode == req.Code
                select new ResEmployeeObj
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = e.EmployeeName,
                    EmployeeCode = e.EmployeeCode,
                    OfficeId = (long)(e.OfficeId != null ? e.OfficeId : 0),
                    OfficeCode = o.OfficeCode,
                    OfficeName = o.OfficeName,
                    KtpNo = e.KtpNo,
                    Gender = e.Gender,
                    IsMarried = e.IsMarried,
                    JoinDt = e.JoinDt,
                    EmployeeAddress = e.EmployeeAddress,
                    EmployeePhoneNumber = e.EmployeePhoneNumber,
                    EmployeeStatus = e.EmployeeStatus,
                    ContractStatus = e.ContractStatus,
                    AssignedStatus = e.AssignedStatus,
                    RefZipcodeId = e.RefZipcodeId,
                    Zipcode = rz.Zipcode,
                    Kecamatan = rz.Kecamatan,
                    Kelurahan = rz.Kelurahan,
                    Kota = rz.Kota,
                    ListEmployeeFamilyObj = (
                    from ef in context.EmployeeFamily
                    where ef.EmployeeId == e.EmployeeId
                    select new ResEmployeeFamilyObj
                    {
                        EmployeeFamilyId = ef.EmployeeFamilyId,
                        EmployeeId = ef.EmployeeId,
                        RefFamilyRelationId = ef.RefFamilyRelationId,
                        FamilyName = ef.FamilyName,
                        FamilyAddress = ef.FamilyAddress,
                        FamilyPhoneNumber = ef.FamilyPhoneNumber

                    }).ToList()
                }).FirstOrDefaultAsync();

            return res;
        }

        public async Task<ResListEmployeeObj> GetAllEmployees()
        {
            ResListEmployeeObj res = new ResListEmployeeObj();

            long zero = 0;

            res.ListEmployee = (from e in context.Employee
                                  select new ResEmployeeObj
                                  {
                                      EmployeeId = e.EmployeeId,
                                      EmployeeName = e.EmployeeName,
                                      EmployeeCode = e.EmployeeCode,
                                      OfficeId = (long)(e.OfficeId != null ? e.OfficeId : zero),
                                      KtpNo = e.KtpNo,
                                      Gender = e.Gender,
                                      IsMarried = e.IsMarried,
                                      JoinDt = e.JoinDt,
                                      EmployeeAddress = e.EmployeeAddress,
                                      EmployeePhoneNumber = e.EmployeePhoneNumber,
                                      EmployeeStatus = e.EmployeeStatus,
                                      ContractStatus = e.ContractStatus,
                                      AssignedStatus = e.AssignedStatus,
                                      RefZipcodeId = e.RefZipcodeId,
                                      ListEmployeeFamilyObj = (from ef in context.EmployeeFamily
                                                               join fr in context.RefFamilyRelation
                                                               on ef.RefFamilyRelationId equals fr.RefFamilyRelationId
                                                               where ef.EmployeeId == e.EmployeeId
                                                               select new ResEmployeeFamilyObj
                                                               {
                                                                   EmployeeFamilyId = ef.EmployeeFamilyId,
                                                                   EmployeeId = ef.EmployeeId,
                                                                   FamilyName = ef.FamilyName,
                                                                   RefFamilyRelationId = ef.RefFamilyRelationId,
                                                                   FamilyRelationName = fr.FamilyRelationName,
                                                                   FamilyAddress = ef.FamilyAddress,
                                                                   FamilyPhoneNumber = ef.FamilyPhoneNumber

                                                               }).ToList()
                                  }).ToList();
            return res;
        }

        public async Task<ResEmployeeObj> GetEmployeeByEmployeeId(ReqByIdObj req)
        {
            ResEmployeeObj res = await (
               from e in context.Employee
               join rz in context.RefZipcode on e.RefZipcodeId equals rz.RefZipcodeId
               join ot in context.Office on e.OfficeId equals ot.OfficeId into tempOffice
               from o in tempOffice.DefaultIfEmpty()
               where e.EmployeeId == req.Id
               select new ResEmployeeObj
               {
                   EmployeeId = e.EmployeeId,
                   EmployeeName = e.EmployeeName,
                   EmployeeCode = e.EmployeeCode,
                   OfficeId = (long)(e.OfficeId != null ? e.OfficeId : 0),
                   OfficeCode = o.OfficeCode,
                   OfficeName = o.OfficeName,
                   KtpNo = e.KtpNo,
                   Gender = e.Gender,
                   IsMarried = e.IsMarried,
                   JoinDt = e.JoinDt,
                   EmployeeAddress = e.EmployeeAddress,
                   EmployeePhoneNumber = e.EmployeePhoneNumber,
                   EmployeeStatus = e.EmployeeStatus,
                   ContractStatus = e.ContractStatus,
                   AssignedStatus = e.AssignedStatus,
                   RefZipcodeId = e.RefZipcodeId,
                   Zipcode = rz.Zipcode,
                   Kecamatan = rz.Kecamatan,
                   Kelurahan = rz.Kelurahan,
                   Kota = rz.Kota,
                   ListEmployeeFamilyObj = (
                   from ef in context.EmployeeFamily
                   join re in context.RefFamilyRelation on ef.RefFamilyRelationId equals re.RefFamilyRelationId
                   where ef.EmployeeId == e.EmployeeId
                   select new ResEmployeeFamilyObj
                   {
                       EmployeeFamilyId = ef.EmployeeFamilyId,
                       EmployeeId = ef.EmployeeId,
                       RefFamilyRelationId = ef.RefFamilyRelationId,
                       FamilyRelationName = re.FamilyRelationName,
                       FamilyName = ef.FamilyName,
                       FamilyAddress = ef.FamilyAddress,
                       FamilyPhoneNumber = ef.FamilyPhoneNumber

                   }).ToList()
               }).FirstOrDefaultAsync();

            return res;
        }

        public async Task<ResListOfficeEmployeeObj> GetEmployeeByOfficeCode(ReqByCodeObj req)
        {
            ResListOfficeEmployeeObj res = new ResListOfficeEmployeeObj();

            res.ListOfficeEmployees = (from e in context.Employee
                                            join o in context.Office on e.OfficeId equals o.OfficeId
                                            where o.OfficeCode == req.Code
                                            select new ResOfficeEmployeeObj
                                            {
                                                EmployeeId = e.EmployeeId,
                                                EmployeeCode = e.EmployeeCode,
                                                EmployeeName = e.EmployeeName,
                                                EmployeeAddress = e.EmployeeAddress,
                                                EmployeePhoneNumber = e.EmployeePhoneNumber,
                                                EmployeeStatus = e.EmployeeStatus,
                                                ContractStatus = e.ContractStatus,
                                                OfficeId = e.OfficeId,
                                                OfficeCode = o.OfficeCode
                                            }).ToList();

            return res;
        }

        public async Task<ResListOfficeEmployeeObj> GetEmployeeWithoutOfficeId(ReqByIdObj req)
        {
            ResListOfficeEmployeeObj res = new ResListOfficeEmployeeObj();

            res.ListOfficeEmployees = (from e in context.Employee
                                            where e.OfficeId == req.Id
                                            select new ResOfficeEmployeeObj
                                            {
                                                EmployeeId = e.EmployeeId,
                                                EmployeeName = e.EmployeeName,
                                                EmployeeAddress = e.EmployeeAddress,
                                                EmployeePhoneNumber = e.EmployeePhoneNumber,
                                                OfficeId = e.OfficeId != null ? e.OfficeId : 0
                                            }).ToList();

            return res;
        }
    }
}

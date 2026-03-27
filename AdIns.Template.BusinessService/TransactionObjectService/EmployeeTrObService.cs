using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.request.employee;
using AdIns.Template.DTO.request.general;
using AdIns.Template.DTO.response.employee;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
   public class EmployeeTrObService : BaseService, IEmployeeTrObService
{
   private readonly TemplateContext context;
   private readonly IRepository repository;

   public EmployeeTrObService(
       TemplateContext context,
       IHttpContextAccessor iHttpContextAccessor,
       Func<BaseDbContext, IRepository> repository
   ) : base(iHttpContextAccessor)
   {
       this.context = context;
       this.repository = repository(context);
   }

   public async Task<string> GenerateEmployeeCode()
   {
       string todayDate = DateTime.Now.ToString("yyMMdd");
       string prefix = "GFH";

       var ms = await context.MasterSequences
           .FirstOrDefaultAsync(x => x.MasterCode == "GFH");

       int nextSeq;

       if (ms == null)
       {
           nextSeq = 1;

           ms = new MasterSequence
           {
               MasterCode = "GFH",
               SequenceName = prefix,
               SeqNo = nextSeq
           };

           await context.MasterSequences.AddAsync(ms);
       }
       else
       {
           if (ms.SequenceName != todayDate)
                {
                    ms.SequenceName = todayDate;
                    ms.SeqNo = 1;
                }

                nextSeq = ms.SeqNo;
       }

       string empCode = $"{prefix}{todayDate}{nextSeq:D4}";

       ms.SeqNo += 1;

       await repository.SaveChangesAsync();

       return empCode;
   }

   public async Task<ResEmployeeListObj> GetAll()
   {
       var data = await context.Employees
           .AsNoTracking()
           .Include(x => x.EmpTaxSchemes)
           .ThenInclude(t => t.RefTaxScheme)
           .Include(x => x.EmployeeFamilies)
           .Include(x => x.RefZipcode)
           .Select(x => new ResEmployeeObj
           {
               EmployeeId = x.EmployeeId,
               EmployeeCode = x.EmployeeCode,
               EmployeeName = x.EmployeeName,
               ContractStatus = x.ContractStatus,
               EmployeeStatus = x.EmployeeStatus,
               AssignedStatus = x.AssignedStatus,
               JoinDt = x.JoinDt,

               OfficeId = x.OfficeId,
               KtpNo = x.KtpNo,
               Gender = x.Gender,
               IsMarried = x.IsMarried,
               EmployeeAddress = x.EmployeeAddress,
               EmployeePhoneNumber = x.EmployeePhoneNumber,
               RefZipcodeId = x.RefZipcodeId,

               Taxes = x.EmpTaxSchemes.Select(t => new ResEmployeeTaxObj
                   {
                       EmpItemKey = t.EmpItemKey,
                       ItemDesc = t.RefTaxScheme.ItemDesc
                   }).ToList(),

               Families = x.EmployeeFamilies.Select(f => new ReqEmployeeFamilyObj
                   {
                       RefFamilyRelationId = f.RefFamilyRelationId,
                       FamilyName = f.FamilyName,
                       FamilyAddress = f.FamilyAddress,
                       FamilyPhoneNumber = f.FamilyPhoneNumber
                   }).ToList(),

               Zipcodetest = x.RefZipcode != null ? new ResZipcodeObj
               {
                   RefZipcodeId = x.RefZipcode.RefZipcodeId,
                   Zipcode = x.RefZipcode.Zipcode,
                   Kecamatan = x.RefZipcode.Kecamatan,
                   Kelurahan = x.RefZipcode.Kelurahan,
                   Kota = x.RefZipcode.Kota
               } : null
           })
           .ToListAsync();

       return new ResEmployeeListObj
       {
           EmployeeList = data
       };
   }

   
   public async Task<ResEmployeeObj> GetByEmployeeCode(ReqByCodeObj req)
   {
        ResEmployeeObj data = await context.Employees
            .AsNoTracking()
            .Include(x => x.EmpTaxSchemes)
            .ThenInclude(t => t.RefTaxScheme)
            .Include(x => x.EmployeeFamilies)
            .Include(x => x.RefZipcode)
            .Include(x => x.Office)
            .Where(x => x.EmployeeCode == req.code)
            .Select(x => new ResEmployeeObj
            {
                EmployeeId = x.EmployeeId,
                EmployeeCode = x.EmployeeCode,
                EmployeeName = x.EmployeeName,
                ContractStatus = x.ContractStatus,
                EmployeeStatus = x.EmployeeStatus,
                AssignedStatus = x.AssignedStatus,
                JoinDt = x.JoinDt,

                OfficeId = x.OfficeId,
                OfficeName = x.Office.OfficeName,
                KtpNo = x.KtpNo,
                Gender = x.Gender,
                IsMarried = x.IsMarried,
                EmployeeAddress = x.EmployeeAddress,
                EmployeePhoneNumber = x.EmployeePhoneNumber,
                RefZipcodeId = x.RefZipcodeId,

                Taxes = x.EmpTaxSchemes.Select(t => new ResEmployeeTaxObj
                {
                    EmpItemKey = t.EmpItemKey,
                    ItemDesc = t.RefTaxScheme.ItemDesc
                }).ToList(),

                Families = x.EmployeeFamilies.Select(f => new ReqEmployeeFamilyObj
                {
                    RefFamilyRelationId = f.RefFamilyRelationId,
                    FamilyName = f.FamilyName,
                    FamilyAddress = f.FamilyAddress,
                    FamilyPhoneNumber = f.FamilyPhoneNumber
                }).ToList(),

                Zipcodetest = x.RefZipcode != null ? new ResZipcodeObj
                {
                    RefZipcodeId = x.RefZipcode.RefZipcodeId,
                    Zipcode = x.RefZipcode.Zipcode,
                    Kecamatan = x.RefZipcode.Kecamatan,
                    Kelurahan = x.RefZipcode.Kelurahan,
                    Kota = x.RefZipcode.Kota
                } : null
            })
            .FirstOrDefaultAsync();

           

       if (data == null)
           throw new Exception("Employee tidak ditemukan");

       return data;
   }

    public async Task<ResEmployeeObj> GetByEmployeeId(ReqByIdObj req)
    {
        ResEmployeeObj data = await context.Employees
            .AsNoTracking()
            .Include(x => x.EmpTaxSchemes)
            .ThenInclude(t => t.RefTaxScheme)
            .Include(x => x.EmployeeFamilies)
            .Include(x => x.RefZipcode)
            .Where(x => x.EmployeeId == req.id)
            .Select(x => new ResEmployeeObj
            {
                EmployeeId = x.EmployeeId,
                EmployeeCode = x.EmployeeCode,
                EmployeeName = x.EmployeeName,
                ContractStatus = x.ContractStatus,
                EmployeeStatus = x.EmployeeStatus,
                AssignedStatus = x.AssignedStatus,
                JoinDt = x.JoinDt,

                OfficeId = x.OfficeId,
                KtpNo = x.KtpNo,
                Gender = x.Gender,
                IsMarried = x.IsMarried,
                EmployeeAddress = x.EmployeeAddress,
                EmployeePhoneNumber = x.EmployeePhoneNumber,
                RefZipcodeId = x.RefZipcodeId,

                Taxes = x.EmpTaxSchemes.Select(t => new ResEmployeeTaxObj
                {
                    EmpItemKey = t.EmpItemKey,
                    ItemDesc = t.RefTaxScheme.ItemDesc
                }).ToList(),

                Families = x.EmployeeFamilies.Select(f => new ReqEmployeeFamilyObj
                {
                    RefFamilyRelationId = f.RefFamilyRelationId,
                    FamilyName = f.FamilyName,
                    FamilyAddress = f.FamilyAddress,
                    FamilyPhoneNumber = f.FamilyPhoneNumber
                }).ToList(),

                Zipcodetest = x.RefZipcode != null ? new ResZipcodeObj
                {
                    RefZipcodeId = x.RefZipcode.RefZipcodeId,
                    Zipcode = x.RefZipcode.Zipcode,
                    Kecamatan = x.RefZipcode.Kecamatan,
                    Kelurahan = x.RefZipcode.Kelurahan,
                    Kota = x.RefZipcode.Kota
                } : null
            })
            .FirstOrDefaultAsync();

        if (data == null)
            throw new Exception("Employee tidak ditemukan");

        return data;
    }
    }
}
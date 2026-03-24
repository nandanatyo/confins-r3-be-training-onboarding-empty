using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService.Employee
{
    public class EmployeeTrService : BaseService, IEmployeeTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;

        public EmployeeTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditEmployee(ReqAddEditEmployeeObj req)
        {
            // Gunakan Full Path untuk menghindari error CS0118
            AdIns.Template.DataModel.Entities.Employee emp;

            if (req.EmployeeId > 0)
            {
                emp = await context.Employee
                    .Include(x => x.Employee_EmployeeFamilies)
                    .Include(x => x.Employee_EmpTaxSchemes)
                    .FirstOrDefaultAsync(x => x.EmployeeId == req.EmployeeId);

                if (emp == null) throw new Exception("Employee not found");

                // Hapus data lama relasi
                context.EmployeeFamily.RemoveRange(emp.Employee_EmployeeFamilies);
                context.EmpTaxScheme.RemoveRange(emp.Employee_EmpTaxSchemes);
            }
            else
            {
                emp = new AdIns.Template.DataModel.Entities.Employee();
                emp.EmployeeCode = await GenerateEmployeeCode();
                await repository.AddAsync(emp);
            }

            emp.EmployeeName = req.EmployeeName;
            emp.KtpNo = req.KtpNo;
            emp.IsMarried = req.IsMarried;
            emp.Gender = req.Gender;
            emp.JoinDt = req.JoinDt;
            emp.EmployeeAddress = req.EmployeeAddress;
            emp.EmployeePhoneNumber = req.EmployeePhoneNumber;
            emp.RefZipcodeId = req.RefZipcodeId;
            emp.ContractStatus = req.ContractStatus;

            // Status wajib sesuai instruksi
            emp.EmployeeStatus = "Active";
            emp.AssignedStatus = "Unassigned";

            // Mapping Family
            if (req.FamilyList != null)
            {
                foreach (var f in req.FamilyList)
                {
                    emp.Employee_EmployeeFamilies.Add(new EmployeeFamily
                    {
                        FamilyName = f.FamilyName,
                        RefFamilyRelationId = f.RefFamilyRelationId,
                        FamilyAddress = f.FamilyAddress,
                        FamilyPhoneNumber = f.FamilyPhoneNumber
                    });
                }
            }

            // Otomatisasi Tax Scheme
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

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException dbEx)
            {
                // Mengambil pesan error terdalam dari database (SQL Server)
                var innerException = dbEx.InnerException?.Message ?? dbEx.Message;

                // Melempar kembali dengan pesan yang lebih spesifik agar muncul di Swagger
                throw new Exception($"Database Error: {innerException}");
            }
            catch (Exception ex)
            {
                // Menangkap error umum lainnya
                var message = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                throw new Exception($"General Error: {message}");
            }
        }

        private async Task<string> GenerateEmployeeCode()
        {
            var today = DateTime.Now.ToString("yyMMdd");

            // Perbaikan error MasterSeqCode: Cek nama field di MasterSequence.cs Anda
            // Jika di class MasterSequence namanya 'MasterSequenceCode', ubah di bawah ini
            var seq = await context.MasterSequence
                .FirstOrDefaultAsync(x => x.MasterSequenceCode == "EMPLOYEE");

            if (seq == null) throw new Exception("Sequence EMPLOYEE tidak ditemukan di database");

            seq.SeqNo += 1;
            return $"EMP{today}{seq.SeqNo.ToString().PadLeft(4, '0')}";
        }
    }
}

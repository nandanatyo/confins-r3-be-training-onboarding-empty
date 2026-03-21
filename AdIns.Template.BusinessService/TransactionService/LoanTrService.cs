using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.loan;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class LoanTrService : BaseService, ILoanTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;

        public LoanTrService(TemplateContext context, IHttpContextAccessor httpContextAccessor, Func<BaseDbContext, IRepository> repository)
            : base(httpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        // 1. GET (Header & Detail)
        public async Task<LoanHeader> GetLoanHeaderById(ReqByIdObj req)
        {
            return await context.Set<LoanHeader>()
                .Include(x => x.LoanDetails)
                    .ThenInclude(d => d.Book)
                .Where(x => x.LoanHeaderId == req.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        // 2. ADDRANGE
        [Decorate(typeof(TransactionHandler))]
        public async Task AddLoanRange(ReqAddLoanObj req)
        {
            // 1. Validasi Tanggal
            if (req.LoanDate.Date > req.LoanDueDate.Date)
                throw new Exception("LOAN_DATE tidak boleh melebihi LOAN_DUE_DATE");

            if (req.ListBook == null || !req.ListBook.Any())
                throw new Exception("Pilih minimal 1 buku.");

            var lastNo = await context.Set<LoanHeader>().Select(x => x.LoanNo).OrderByDescending(x => x).FirstOrDefaultAsync();
            int nextId = (lastNo != null) ? int.Parse(lastNo.Substring(2)) + 1 : 1;
            string loanCode = "LN" + nextId.ToString().PadLeft(8, '0');

            // 3. Inisialisasi Header
            LoanHeader header = new LoanHeader
            {
                LoanNo = loanCode,
                BorrowerName = req.BorrowerName,
                LoanDate = DateTime.Now,
                LoanDueDate = req.LoanDueDate,
                Status = "Active",
                FineAmount = 0 // Tipe decimal
            };

            // 4. STEP 1: SIMPAN HEADER (Wajib agar dapat ID dari DB)
            await repository.AddAsync(header);
            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Gagal simpan Header: " + ex.InnerException?.Message ?? ex.Message);
            }

            // 5. STEP 2: LOOP DETAIL
            foreach (var book in req.ListBook)
            {
                var currentBook = await context.Set<Book>().FirstOrDefaultAsync(x => x.BookId == book.BookId);
                if (currentBook == null) throw new Exception($"Buku ID {book.BookId} tidak ditemukan");
                if (currentBook.StockAvailable <= 0) throw new Exception($"Stok '{currentBook.BookTitle}' habis");

                // Kurangi stok buku
                currentBook.StockAvailable -= 1;

                LoanDetail detail = new LoanDetail
                {
                    LoanHeaderId = header.LoanHeaderId,
                    BookId = book.BookId,
                };
                await repository.AddAsync(detail);
            }

            // 6. STEP 3: SIMPAN DETAIL & UPDATE STOK
            try
            {
                await repository.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                var message = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                throw new Exception("DATABASE ERROR: " + message);
            }
        }

        // 3. RETURN LOAN (Logic Denda & Status)
        [Decorate(typeof(TransactionHandler))]
        public async Task ReturnLoan(ReqByIdObj req)
        {
            var header = await context.Set<LoanHeader>()
                .Include(x => x.LoanDetails)
                .FirstOrDefaultAsync(x => x.LoanHeaderId == req.Id);

            if (header == null) throw new Exception("Peminjaman tidak ditemukan");

            header.Status = "Finished";
            header.ReturnDate = DateTime.Now;

            // Perbaikan Error CS1061:
            // Gunakan .Value.Date karena ReturnDate dan LoanDueDate mungkin nullable
            if (header.ReturnDate.HasValue && header.LoanDueDate != null)
            {
                if (header.ReturnDate.Value.Date > header.LoanDueDate.Date)
                {
                    // Menghitung selisih hari
                    TimeSpan diff = header.ReturnDate.Value.Date - header.LoanDueDate.Date;
                    header.FineAmount = (int)diff.TotalDays * 5000;
                }
            }

            // Kembalikan Stok
            foreach (var detail in header.LoanDetails)
            {
                var book = await context.Set<Book>().FirstOrDefaultAsync(x => x.BookId == detail.BookId);
                if (book != null) book.StockAvailable += 1;
            }
            await repository.SaveChangesAsync();
        }

        // 4. DELETERANGE
        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteLoanRange(ReqByIdObj req)
        {
            var header = await context.Set<LoanHeader>()
                .Include(x => x.LoanDetails)
                .FirstOrDefaultAsync(x => x.LoanHeaderId == req.Id);

            if (header == null) return;

            // Kembalikan stok sebelum dihapus
            foreach (var detail in header.LoanDetails)
            {
                var book = await context.Set<Book>().FirstOrDefaultAsync(x => x.BookId == detail.BookId);
                if (book != null) book.StockAvailable += 1;
                repository.Remove(detail);
            }

            repository.Remove(header);
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task EditLoan(ReqEditLoanObj req)
        {
            // 1. Cari Header yang akan diedit
            var header = await context.LoanHeader
                .FirstOrDefaultAsync(x => x.LoanHeaderId == req.LoanHeaderId);

            if (header == null) throw new Exception("Data peminjaman tidak ditemukan.");

            // 2. Validasi Bisnis (Contoh: Tidak boleh edit jika sudah Finished)
            if (header.Status == "Finished")
                throw new Exception("Transaksi yang sudah selesai tidak dapat diubah.");

            // 3. Update Property
            header.BorrowerName = req.BorrowerName;
            header.LoanDueDate = req.LoanDueDate;
            header.Status = req.Status;

            // 4. Save Changes
            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Gagal mengupdate data: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }
    }
}
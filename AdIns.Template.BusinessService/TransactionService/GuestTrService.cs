using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Response.Guest;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class GuestTrService : BaseService, IGuestTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IGuestTrObService guestTrObService;

        public GuestTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, IGuestTrObService guestTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.guestTrObService = guestTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Guest> AddEditGuest(ReqAddEditGuestObj request)
        {
            try
            {
                ResGuestObj existingGuestByIdNo = await guestTrObService.GetGuestByIdNo(request.IdNo);

                bool isEdit = request.GuestId.HasValue && request.GuestId.Value > 0;

                if (isEdit)
                {
                    if (existingGuestByIdNo != null && existingGuestByIdNo.GuestId != request.GuestId.Value)
                    {
                        throw new Exception("ID NO already exists for another guest");
                    }

                    Guest existingGuest = await context.Guests
                        .FirstOrDefaultAsync(g => g.GuestId == request.GuestId.Value);

                    if (existingGuest == null)
                    {
                        throw new Exception("Guest not found");
                    }

                    existingGuest.FullName = request.FullName;
                    existingGuest.Email = request.Email;
                    existingGuest.IdNo = request.IdNo;
                    existingGuest.Phone = request.Phone;
                    existingGuest.IsVip = request.IsVip;
                    existingGuest.Address = request.Address;
                    existingGuest.Zipcode = request.Zipcode;
                    existingGuest.Kecamatan = request.Kecamatan;
                    existingGuest.Kelurahan = request.Kelurahan;
                    existingGuest.City = request.City;

                    await repository.SaveChangesAsync();
                    return existingGuest;
                }
                else
                {
                    if (existingGuestByIdNo != null)
                    {
                        throw new Exception("ID NO already exists");
                    }

                    Guest newGuest = new Guest()
                    {
                        FullName = request.FullName,
                        Email = request.Email,
                        IdNo = request.IdNo,
                        Phone = request.Phone,
                        IsVip = request.IsVip,
                        Address = request.Address,
                        Zipcode = request.Zipcode,
                        Kecamatan = request.Kecamatan,
                        Kelurahan = request.Kelurahan,
                        City = request.City
                    };

                    await repository.AddAsync(newGuest);
                    await repository.SaveChangesAsync();
                    return newGuest;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in AddEditGuest: {ex.Message}", ex);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteGuest(ReqByIdObj req)
        {
            try
            {
                ResGuestObj guest = await guestTrObService.GetGuestById(req);

                if (guest == null)
                {
                    throw new Exception("Guest not found");
                }

                Guest guestEntity = await context.Guests
                    .FirstOrDefaultAsync(g => g.GuestId == req.Id);

                repository.Remove(guestEntity);
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("Cannot delete guest because guest already have reservation", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting guest: {ex.Message}", ex);
            }
        }


    }
}

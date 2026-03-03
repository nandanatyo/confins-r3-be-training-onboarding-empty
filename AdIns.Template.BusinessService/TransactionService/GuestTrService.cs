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
        public async Task AddGuest(ReqAddEditGuestObj request)
        {
            try
            {

                ResGuestObj existingGuest = await guestTrObService.GetGuestByIdNo(request.IdNo);
                if (existingGuest != null)
                {
                    throw new Exception("ID NO already exists");
                }

                Guest guest = new Guest()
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

                await repository.AddAsync(guest);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding guest: {ex.Message}", ex);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Guest> EditGuest(ReqAddEditGuestObj request)
        {
            try
            {
                if (!request.GuestId.HasValue)
                {
                    throw new Exception("Guest ID is required for edit");
                }

                Guest guest = await context.Guests
                    .FirstOrDefaultAsync(g => g.GuestId == request.GuestId.Value);

                if (guest == null)
                {
                    throw new Exception("Guest not found");
                }

    
                ResGuestObj existingGuest = await guestTrObService.GetGuestByIdNo(request.IdNo);
                if (existingGuest != null && existingGuest.GuestId != request.GuestId.Value)
                {
                    throw new Exception("ID NO already exists");
                }

                guest.FullName = request.FullName;
                guest.Email = request.Email;
                guest.IdNo = request.IdNo;
                guest.Phone = request.Phone;
                guest.IsVip = request.IsVip;
                guest.Address = request.Address;
                guest.Zipcode = request.Zipcode;
                guest.Kecamatan = request.Kecamatan;
                guest.Kelurahan = request.Kelurahan;
                guest.City = request.City;

                await repository.SaveChangesAsync();

                return guest;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error editing guest: {ex.Message}", ex);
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
            catch (Exception ex)
            {
                throw new Exception($"Error deleting guest: {ex.Message}", ex);
            }
        }


    }
}

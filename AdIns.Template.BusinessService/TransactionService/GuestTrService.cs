using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using DocumentFormat.OpenXml.Office2010.Drawing;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Ocsp;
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
        private readonly IGuestTrObService iGuestTrObService;

        public GuestTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository, 
            IGuestTrObService iGuestTrObService, IHttpContextAccessor iHttpContextAssesor) : base(iHttpContextAssesor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iGuestTrObService = iGuestTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Guest> AddGuest(ReqAddGuestObj request)
        {
            Guest guest;

            if (request.GuestId == 0)
            {
                guest = await context.Guests.Where(x => x.IdNo == request.IdNo).FirstOrDefaultAsync();
                if (guest != null)
                {
                    throw new Exception("Id No already exists");
                }


                Guest newGuest = new Guest()
                {
                    FullName = request.FullName.ToUpper(),
                    Email = request.Email,
                    IdNo = request.IdNo,
                    Phone = request.Phone,
                    IsVip = request.IsVip,
                    Address = request.Address,
                    ZipCode = request.ZipCode,
                    Kecamatan = request.Kecamatan,
                    Kelurahan = request.Kelurahan,
                    City = request.City
                };

                await repository.AddAsync(newGuest);
            }
            else
            {
                guest = await context.Guests.Where(x => x.IdNo == request.IdNo).FirstOrDefaultAsync();

                Guest existingIdNo = context.Guests
                    .Where(x => x.IdNo == request.IdNo)
                    .FirstOrDefault();

                if (existingIdNo != null && request.IdNo != guest.IdNo)
                {
                    throw new AdInsCustomException(ExceptionConstant.DUPL_CODE);
                }
                else
                {
                    //masukkan data baru yang sudah diedit
                    guest.FullName = request.FullName.ToUpper();
                    guest.IdNo = request.IdNo;
                    guest.Email = request.Email;
                    guest.Phone = request.Phone;
                    guest.IsVip = request.IsVip;
                    guest.Address = request.Address;
                    guest.ZipCode = request.ZipCode;
                    guest.Kecamatan = request.Kecamatan;
                    guest.Kelurahan = request.Kelurahan;
                    guest.City = request.City;

                }

            }
                //masukan data baru
                try
                {
                    await repository.SaveChangesAsync();
                    return guest;
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.InnerException.ToString());
                }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task EditGuest(ReqEditGuestObj request)
        {
            try
            {
                //masukkan ke object
                //ReqByNoObj reqByNoObj = new ReqByNoObj()
                //{
                //    No = request.IdNo
                //};
                //cek data idno kosong tidak, kalau tidak baru dilanjut, kalau kosong throw exception
                Guest guest = await context.Guests.Where(x => x.IdNo == request.IdNo).FirstOrDefaultAsync();
                if (guest == null)
                {
                    throw new Exception("Id No not found");
                }
                else
                {
                    //masukkan data baru yang sudah diedit
                    guest.FullName = request.FullName;
                    guest.Email = request.Email;
                    guest.Phone = request.Phone;
                    guest.IsVip = request.IsVip;
                    guest.Address = request.Address;
                    guest.ZipCode = request.ZipCode;
                    guest.Kecamatan = request.Kecamatan;
                    guest.Kelurahan = request.Kelurahan;
                    guest.City = request.City;

                    await repository.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }


        [Decorate(typeof(TransactionHandler))]
        public async Task DelGuest(ReqDelGuestObj request)
        {
            try
            {
                //masukin ke object
                ReqByIdObj reqByIdObj = new ReqByIdObj()
                {
                    Id = request.GuestId
                };
                //validasi idno ada atau null

                Guest guest = await context.Guests.Where(x => x.GuestId == request.GuestId).FirstOrDefaultAsync();
                if (guest == null)
                {
                    throw new Exception("Guest ID not found");
                }
                else
                {
                    repository.Remove(guest);
                    await repository.SaveChangesAsync();

                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }



    }
}

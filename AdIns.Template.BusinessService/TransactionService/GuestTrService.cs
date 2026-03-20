using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Request.Room;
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
        private TemplateContext context;
        private IRepository repository;
        private readonly IGuestTrObService iGuestTrObService;

        public GuestTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IGuestTrObService iGuestTrObService
            ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iGuestTrObService = iGuestTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddAndEditGuest(ReqAddAndEditGuestObj req)
        {
            var existingIdNo = await context.Set<Guest>().FirstOrDefaultAsync(x => x.IdNo == req.IdNo);

            if (existingIdNo != null)
            {
                throw new Exception("Id No already exists");
            }
            ReqGetGuestByIdNo reqByIdNoObj = new ReqGetGuestByIdNo()
            {
                IdNo = req.IdNo
            };

            Guest currentGuest = await iGuestTrObService.GetGuestByIdNo(reqByIdNoObj);

            if (currentGuest != null)
            {
                //edit
                currentGuest.FullName = req.FullName;
                currentGuest.Email = req.Email;
                currentGuest.IdNo = req.IdNo;
                currentGuest.Phone = req.Phone;
                currentGuest.IsVip = req.IsVip;
                currentGuest.Address = req.Address;
                currentGuest.Zipcode = req.Zipcode;
                currentGuest.Kecamatan = req.Kecamatan;
                currentGuest.Kelurahan = req.Kelurahan;
                currentGuest.City = req.City;
            }
            else
            {
                Guest newGuest = new Guest()
                {
                    FullName = req.FullName,
                    Email = req.Email,
                    IdNo = req.IdNo,
                    Phone = req.Phone,
                    IsVip = req.IsVip,
                    Address = req.Address,
                    Zipcode = req.Zipcode,
                    Kecamatan = req.Kecamatan,
                    Kelurahan = req.Kelurahan,
                    City = req.City

                };
                await repository.AddAsync(newGuest);
            }
            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteGuest(ReqDeleteGetGuestById req)
        {
            ReqByIdObj reqByIdObj = new ReqByIdObj()
            {
                id = req.Id
            };

            Guest currentGuest = await iGuestTrObService.GetGuestByGuestId(reqByIdObj);

            // Kalo gada product
            if (currentGuest == null)
            {
                string[] err = { "Id No " + req.Id };
                throw new Exception("Data Not Found");
            }

            // Delete product
            repository.Remove(currentGuest);

            // Save changes
            await repository.SaveChangesAsync();
        }

    }
}

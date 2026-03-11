using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.Guest;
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

        public GuestTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository, IGuestTrObService iGuestTrObService)
            : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iGuestTrObService = iGuestTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditGuest (ReqAddEditGuestObj req)
        {
            ReqByNameObj reqByNameObj = new ReqByNameObj()
            {
                name = req.FullName
            };

            Guest currentGuest = await iGuestTrObService.GetGuestByFullName(reqByNameObj);

            if (currentGuest != null)
            {
                if (currentGuest.IdNo == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
                }
                currentGuest.FullName = req.FullName.ToUpper();
                currentGuest.Email = req.Email;
                currentGuest.IdNo = req.IdNo;
                currentGuest.Phone = req.Phone;
                currentGuest.IsVip = req.isVip;
                currentGuest.Address = req.Address;
                currentGuest.Zipcode = req.Zipcode;
                currentGuest.Kecamatan = req.Kecamatan;
                currentGuest.Kelurahan = req.Kelurahan;
                currentGuest.City = req.City;
            }
            else
            {
                bool isDuplicateIdNo = await context.Guest.AnyAsync(g => g.IdNo == req.IdNo);
                if (isDuplicateIdNo)
                {
                    throw new AdInsCustomException(ExceptionConstant.DUPL_DATA);
                }

                Guest newGuest = new Guest()
                {
                    FullName = req.FullName.ToUpper(),
                    Email = req.Email,
                    IdNo = req.IdNo,
                    Phone = req.Phone,
                    IsVip = req.isVip,
                    Address = req.Address,
                    Zipcode = req.Zipcode,
                    Kecamatan = req.Kecamatan,
                    Kelurahan = req.Kelurahan,
                    City = req.City
                };
                await repository.AddAsync(newGuest);
            }
            await repository.SaveChangesAsync();
        }
        public async Task DeleteGuest (ReqDeleteGuestObj req)
        {

            ReqByIdObj reqByIdObj = new ReqByIdObj()
            {
                id = req.Id
            };

            Guest currentGuest = await iGuestTrObService.GetGuestByGuestId(reqByIdObj);

            if(currentGuest == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }
            repository.Remove(currentGuest);
            await repository.SaveChangesAsync();
        }
    }
}

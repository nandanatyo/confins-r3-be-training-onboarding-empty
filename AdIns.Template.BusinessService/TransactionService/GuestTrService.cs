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
using Microsoft.AspNetCore.Http;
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
            IGuestTrObService iGuestTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iGuestTrObService = iGuestTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddGuest(ReqAddGuestObj req)
        {
            ReqByIdNoObj reqGuestIdNo = new ReqByIdNoObj()
            {
                No = req.IdNo
            };

            ResGuestObj existGuest = iGuestTrObService.GetGuestByIdNo(reqGuestIdNo).Result;
            if (existGuest != null) 
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_ID_NO,
                    new[] {"Guest with same ID NO already exist"});
            }

            Guest newGuest = new Guest();
            newGuest.FullName = req.FullName;
            newGuest.Email = req.Email;
            newGuest.IdNo = req.IdNo;
            newGuest.Phone = req.Phone;
            newGuest.IsVip = req.IsVip;
            newGuest    .Address = req.Address;
            newGuest.Zipcode = req.Zipcode;
            newGuest.Kecamatan = req.Kecamatan;
            newGuest.Kelurahan = req.Kelurahan;
            newGuest.City = req.City;

            try
            {
                await repository.AddAsync(newGuest);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task EditGuest(ReqEditGuestObj req)
        {
            ReqByIdObj reqByIdObj = new ReqByIdObj()
            {
                id = req.GuestId
            };

            ResGuestObj currGuest = iGuestTrObService.GetGuestById(reqByIdObj).Result;
            if (currGuest == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                    new[] { "Guest is not found" });
            }

            if (currGuest.IdNo != req.IdNo)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                    new[] { "Guest with same ID NO is not found" });
            }

            currGuest.FullName = req.FullName;
            currGuest.Email = req.Email;
            currGuest.IdNo = req.IdNo;
            currGuest.Phone = req.Phone;
            currGuest.IsVip = req.IsVip;
            currGuest.Address = req.Address;
            currGuest.Zipcode = req.Zipcode;
            currGuest.Kecamatan = req.Kecamatan;
            currGuest.Kelurahan = req.Kelurahan;
            currGuest.City = req.City;

            //try
            //{
                await repository.SaveChangesAsync();
                await repository.SaveChangesAsync();
                await repository.SaveChangesAsync();
            //}
            //catch (Exception ex)
            //{
            //    throw new Exception(ex.InnerException.ToString());
            //}
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteGuest(ReqDeleteGuestObj req)
        {
            ReqByIdObj reqByIdObj = new ReqByIdObj()
            {
                id = req.GuestId
            };

            ResGuestObj currGuest = iGuestTrObService.GetGuestById(reqByIdObj).Result;
            if (currGuest == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                    new[] { "Guest is not found" });
            }

            if (currGuest.IdNo != req.IdNo)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                    new[] { "Guest with same ID NO is not found" });
            }

            try
            {
                repository.Remove(currGuest);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }
    }
}

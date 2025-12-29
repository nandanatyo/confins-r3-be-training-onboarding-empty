using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.DataModel.Rule;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.CustomObj;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Rule.Request.Cust;
using AdIns.Template.DTO.Rule.Response.Cust;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Rule;
using Azure;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class CustTrService : BaseService, ICustTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly ICustTrObService iCustTrObService;
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;

        public CustTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, ICustTrObService iCustTrObService,
            IConfiguration iConfiguration, IIntegrationService iIntegrationService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iCustTrObService = iCustTrObService;
            this.iConfiguration = iConfiguration;
            this.iIntegrationService = iIntegrationService;     
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Cust> AddCustAndCustAddr(ReqAddCustAndListCustAddrObj request)
        {
            //Validasi customer
            ReqByNameObj reqByName = new ReqByNameObj()
            {
                Name = request.CustFullName
            };

            Cust existingCust = iCustTrObService.GetCustByCustFullName(reqByName).Result;

            if (existingCust != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_NAME);
            }

            //Validasi ListCustAddrs
            if (request.ListCustAddrs == null || request.ListCustAddrs.ListCustAddr == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "ListCustAddrs or ListCustAddr is null" });
            }

            //Buat model baru
            Cust newCust = new Cust()
            {
                CustFullName = request.CustFullName,
                Dob = request.Dob,
                BankName = request.BankName,
                BankBranch = request.BankBranch,
                BankAccountNo = request.BankAccountNo,
                IdNo = request.IdNo,
                Gender = request.Gender,
                IsMarried = request.IsMarried,
                RefIdentityTypeId = request.RefIdentityTypeId,
            };

            List<CustAddrObj> listReq = request.ListCustAddrs.ListCustAddr;

            // Cust_Addr
            foreach (CustAddrObj custAddrObj in listReq)
            {
                CustAddr newAddr = new CustAddr()
                {
                    CustId = custAddrObj.CustId,
                    RefAddrId = custAddrObj.RefAddrId,
                    Address = custAddrObj.Address
                };
                newCust.Cust_Addrs.Add(newAddr);
            }
            try
            {
                await repository.AddAsync(newCust);
                await repository.SaveChangesAsync();

                return newCust;
            }

            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }


        [Decorate(typeof(TransactionHandler))]
        public async Task EditCustAndCustAddr(ReqAddCustAndListCustAddrObj request)
        {
            ReqByIdNoObj reqByIdNo = new ReqByIdNoObj()
            {
                IdNo = request.IdNo,
            };

            Cust currCust = await iCustTrObService.GetCustByCustIdNo(reqByIdNo);

            if (currCust == null)
            {
                string[] err = { "Customer with name " + request.IdNo + " not found." };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }

            if (request.ListCustAddrs == null || request.ListCustAddrs.ListCustAddr == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "ListCustAddrs or ListCustAddr is null" });
            }

            currCust.CustFullName = request.CustFullName;
            currCust.Dob = request.Dob;
            currCust.BankName = request.BankName;
            currCust.BankBranch = request.BankBranch;
            currCust.BankAccountNo = request.BankAccountNo;
            currCust.IdNo = request.IdNo;
            currCust.Gender = request.Gender;
            currCust.IsMarried = request.IsMarried;
            currCust.RefIdentityTypeId = request.RefIdentityTypeId;

            List<CustAddrObj> listReq = request.ListCustAddrs.ListCustAddr;
            List<CustAddr> listCustAddr = (from ca in context.CustAddr
                                           join cust in context.Cust on ca.CustId equals cust.CustId
                                           where cust.IdNo == request.IdNo
                                           select ca).ToList();
            foreach (CustAddr custAddr in listCustAddr)
            {
                repository.Remove(custAddr);
            }
            //currCust.Cust_Addrs.Clear();

            await repository.SaveChangesAsync();

            foreach (CustAddrObj custAddrObj in listReq)
            {
                CustAddr newAddr = new CustAddr()
                {
                    CustId = currCust.CustId,
                    RefAddrId = custAddrObj.RefAddrId,
                    Address = custAddrObj.Address
                };
                currCust.Cust_Addrs.Add(newAddr);
            }

            await repository.SaveChangesAsync();
        }

        // Mendekorasi method dengan TransactionHandler untuk menangani transaksi secara otomatis
        [Decorate(typeof(TransactionHandler))]
        public async Task<ResCustGenderRuleObj> CheckCustomerGenderRule(ReqByIdObj req)
        {
            try
            {
                // Inisialisasi objek response dengan null
                ResCustGenderRuleObj response = null;

                // Menentukan nama rule set yang akan digunakan
                string RuleSetName = "CHECK CUSTOMER GENDER";

                // Mengambil data customer berdasarkan ID yang diberikan dalam request
                var customerData = iCustTrObService.GetCustByCustId(req).Result;

                // Membuat objek yang akan dikirim ke rule engine
                var objReqToSend = new
                {
                    customerData.Gender, // Mengambil hanya atribut Gender dari data customer
                };

                // Membuat objek RuleObject untuk dieksekusi di rule engine
                RuleObject ruleCheckGender = new RuleObject();
                ruleCheckGender.RuleSetName = RuleSetName;

                // Menambahkan data customer dan objek hasil rule ke RuleDataObjects
                ruleCheckGender.RuleDataObjects.Add("Customer", objReqToSend);
                ruleCheckGender.RuleDataObjects.Add("ResultCustGender", new ResCustGenderRuleObj());

                // Membungkus objek RuleObject dalam request untuk dikirim ke rule engine
                RequestRuleObject reqCheckCustomerGender = new RequestRuleObject { RequestObject = ruleCheckGender };

                // Mengeksekusi rule engine secara asynchronous
                ResponseRuleObject resCheckCustomerGender = await RuleService.ExecuteRuleSet(reqCheckCustomerGender);

                // Mengambil hasil eksekusi rule engine dan mengkonversinya ke ResCustGenderRuleObj
                response = resCheckCustomerGender.ReturnObject.RuleDataObjects[CommonConstant.RULE_OBJ_RES_CUST_GENDER]
                    .Convert<ResCustGenderRuleObj>();

                // Mengembalikan hasil response
                return response;
            }
            catch
            {
                // Jika terjadi error, lempar exception khusus yang menunjukkan rule tidak ditemukan
                throw new AdInsCustomException(ExceptionConstant.PROD_RULE_NOT_FOUND);
            }
        }


        [Decorate(typeof(TransactionHandler))]
        public async Task<ResListCustFamilyRuleObj> CheckCustomerFamilyRule(ReqByIdObj req)
        {
            try
            {
                //Membuat object untuk menampung response
                ResListCustFamilyRuleObj response = null;

                //Membuat RuleSetName
                string RuleSetName = "CUSTOMER FAMILY CHECK";

                //Mengambil data yang diperlukan dan membuat object untuk dimasukkan ke dalam Rule File
                var customerData = iCustTrObService.GetCustByCustId(req).Result;

                var objReqToSend = new
                {
                    IsMarried = customerData.IsMarried ? "Yes" : "No",
                    customerData.Gender
                };

                RuleObject ruleCheckMarried = new RuleObject();

                ruleCheckMarried.RuleSetName = RuleSetName;

                ruleCheckMarried.RuleDataObjects.Add("Customer", objReqToSend);
                ruleCheckMarried.RuleDataObjects.Add("ResultCustFamily", new ResListCustFamilyRuleObj());

                //Melakukan request ke rule enginenya
                RequestRuleObject reqCheckCustomerFamily = new RequestRuleObject { RequestObject = ruleCheckMarried };

                //Melakukan ExecuteRuleSet dan menampung responsenya
                ResponseRuleObject resCheckCustomerFamily = await RuleService.ExecuteRuleSet(reqCheckCustomerFamily);

                response = resCheckCustomerFamily.ReturnObject.RuleDataObjects[CommonConstant.RULE_OBJ_RES_CUST_FAMILY].Convert<ResListCustFamilyRuleObj>();

                return response;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResCheckSellingRateObj> CheckSellingRate(ReqByIdObj req)
        {
            try
            {
                ResCheckSellingRateObj response = null;
                string RuleSetName = "CHECK PROD SELLING RATE";

                Cust customerData = iCustTrObService.GetCustByCustId(req).Result;

                int Age = DateTime.Now.Year - customerData.Dob.Year;

                RequestCheckSellingRateObj objReqToSend = new RequestCheckSellingRateObj
                {
                    Gender = customerData.Gender,
                    Age = Age,
                    IsMarried = customerData.IsMarried ? "Yes" : "No"
                };

                RuleObject ruleCheckSellingRate = new RuleObject();

                ruleCheckSellingRate.RuleSetName = RuleSetName;

                ruleCheckSellingRate.RuleDataObjects.Add("Customer", objReqToSend);
                ruleCheckSellingRate.RuleDataObjects.Add("ResultSellingRate", new ResCheckSellingRateObj());

                RequestRuleObject reqCheckSellingRate = new RequestRuleObject { RequestObject = ruleCheckSellingRate };

                ResponseRuleObject resCheckSellingRate = await RuleService.ExecuteRuleSet(reqCheckSellingRate);

                response = resCheckSellingRate.ReturnObject.RuleDataObjects[CommonConstant.RULE_OBJ_RES_SELLING_RATE].Convert<ResCheckSellingRateObj>();

                return response;
            }
            catch
            {
                throw new AdInsCustomException(ExceptionConstant.PROD_RULE_NOT_FOUND);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResCheckIdNoObj> CheckNegativeCustomer(ReqByIdObj req)
        {
            try
            {
                ResCheckIdNoObj response = null;
                string RuleSetName = "CHECK NEGATIVE CUSTOMER";

                OrderH order = await context.OrderH
                .Where(o => o.OrderHId == req.Id)
                .FirstOrDefaultAsync();

                if (order == null)
                    throw new Exception("Order tidak ditemukan.");

                Cust cust = await context.Cust
                .Where(c => c.CustId == order.CustId)
                .FirstOrDefaultAsync();

                if (cust == null)
                    throw new Exception("Customer tidak ditemukan.");

                ReqByIdObj reqById = new ReqByIdObj
                {
                    Id = cust.CustId
                };

                Cust customerData = iCustTrObService.GetCustByCustId(reqById).Result;

                RequestNegativeCustomerObj objReqToSend = new RequestNegativeCustomerObj
                {
                    Gender = customerData.Gender,
                    IdNo = customerData.IdNo,
                };

                RuleObject ruleCheckNegativeCustomer = new RuleObject();

                ruleCheckNegativeCustomer.RuleSetName = RuleSetName;

                ruleCheckNegativeCustomer.RuleDataObjects.Add("Customer", objReqToSend);
                ruleCheckNegativeCustomer.RuleDataObjects.Add("ResultNegativeCustomer", new ResCheckIdNoObj());

                RequestRuleObject reqCheckNegativeCustomer = new RequestRuleObject { RequestObject = ruleCheckNegativeCustomer };

                ResponseRuleObject resCheckNegativeCustomer = await RuleService.ExecuteRuleSet(reqCheckNegativeCustomer);

                response = resCheckNegativeCustomer.ReturnObject.RuleDataObjects[CommonConstant.RULE_OBJ_RES_NEGATIVE_CUST].Convert<ResCheckIdNoObj>();

                return response;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResCustDiscountObj> EvaluateCustomerDiscount(ReqByIdObj req)
        {
            try
            {
                ResCustDiscountObj response = null;
                string RuleSetName = "CUSTOMER PRODUCT DISCOUNT";

                Cust customerData = iCustTrObService.GetCustByCustId(req).Result;

                int Age = DateTime.Now.Year - customerData.Dob.Year;

                RequestCustDiscountRuleObj objReqToSend = new RequestCustDiscountRuleObj
                {
                    Gender = customerData.Gender,
                    Age = Age
                };

                RuleObject ruleCustomerDiscount = new RuleObject();

                ruleCustomerDiscount.RuleSetName = RuleSetName;

                ruleCustomerDiscount.RuleDataObjects.Add(CommonConstant.RULE_OBJ_CUSTOMER, objReqToSend);
                ruleCustomerDiscount.RuleDataObjects.Add(CommonConstant.RULE_OBJ_RES_CUST_DISCOUNT, new ResCustDiscountObj());

                RequestRuleObject reqCustomerDiscount = new RequestRuleObject { RequestObject = ruleCustomerDiscount };

                ResponseRuleObject resCustomerDiscount = await RuleService.ExecuteRuleSet(reqCustomerDiscount);

                response = resCustomerDiscount.ReturnObject.RuleDataObjects[CommonConstant.RULE_OBJ_RES_CUST_DISCOUNT].Convert<ResCustDiscountObj>();
                return response;
            }
            catch
            {
                throw new AdInsCustomException(ExceptionConstant.PROD_RULE_NOT_FOUND);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddCustDiscount(ReqCustDiscObj req)
        {
            ReqByIdObj reqByIdObj = new ReqByIdObj()
            {
                Id = req.CustId
            };

            ResCustDiscountObj discount = EvaluateCustomerDiscount(reqByIdObj).Result;

            if (discount.DiscountValue <= 0 || discount.DiscountValue > 100)
                throw new AdInsCustomException(ExceptionConstant.DISCOUNT_NOT_VALID);

            CustDiscount newCustDiscount = new CustDiscount()
            {
                CustId = req.CustId,
                DiscountValue = discount.DiscountValue,
            };

            await repository.AddAsync(newCustDiscount);
            await repository.SaveChangesAsync();
        }

<<<<<<< HEAD

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResCheckSellingRateObj> CheckSellingRateByJob(RequestCheckSellingRateByJobObj req)
        {
            try
            {
                ResCheckSellingRateObj response = null;
                string RuleSetName = "CHECK PROD SELLING RATES BY JOB";

                //Cust customerData = iCustTrObService.GetCustByCustId(req).Result;

                //int Age = DateTime.Now.Year - customerData.Dob.Year;

                RequestCheckSellingRateByJobObj objReqToSend = new RequestCheckSellingRateByJobObj
                {
                    JobName = req.JobName,
                    Income = req.Income,
                    Tenor = req.Tenor
                };

                RuleObject ruleCheckSellingRate = new RuleObject();

                ruleCheckSellingRate.RuleSetName = RuleSetName;

                ruleCheckSellingRate.RuleDataObjects.Add("Customer", objReqToSend);
                ruleCheckSellingRate.RuleDataObjects.Add("ResultSellingRate", new ResCheckSellingRateObj());

                RequestRuleObject reqCheckSellingRate = new RequestRuleObject { RequestObject = ruleCheckSellingRate };

                ResponseRuleObject resCheckSellingRate = await RuleService.ExecuteRuleSet(reqCheckSellingRate);

                response = resCheckSellingRate.ReturnObject.RuleDataObjects[CommonConstant.RULE_OBJ_RES_SELLING_RATE].Convert<ResCheckSellingRateObj>();

                return response;
            }
            catch (Exception ex) 
            {
                throw new AdInsCustomException(ExceptionConstant.PROD_RULE_NOT_FOUND);
            }
        }
=======
        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditCust(ReqAddEditCustObj request)
        {
            Console.WriteLine("ter hit");
            ReqByIdNoObj reqByIdNo = new ReqByIdNoObj()
            {
                IdNo = request.IdNo,
            };

            Cust currCustomer = await iCustTrObService.GetCustByCustIdNo(reqByIdNo);

            if (currCustomer != null)
            {
                currCustomer.CustFullName = request.CustFullName;
                currCustomer.Dob = request.Dob;
                currCustomer.BankName = request.BankName;
                currCustomer.BankBranch = request.BankBranch;
                currCustomer.BankAccountNo = request.BankAccountNo;
                currCustomer.Gender = request.Gender;
                currCustomer.IsMarried = request.IsMarried;
                currCustomer.RefIdentityTypeId = request.RefIdentityTypeId;
            }
            else
            {
                Cust newCust = new Cust()
                {
                    CustFullName = request.CustFullName,
                    Dob = request.Dob,
                    BankName = request.BankName,
                    BankBranch = request.BankBranch,
                    BankAccountNo = request.BankAccountNo,
                    IdNo = request.IdNo,
                    Gender = request.Gender,
                    IsMarried = request.IsMarried,
                    RefIdentityTypeId = request.RefIdentityTypeId,
                };

                await repository.AddAsync(newCust);
            }
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddCustAndWishlist(ReqAddCustAndWishlistObj request)
        {
            ReqByIdNoObj reqByIdNo = new ReqByIdNoObj
            {
                IdNo = request.IdNo
            };

            Cust existingCust = await iCustTrObService.GetCustByCustIdNo(reqByIdNo);
            if (existingCust != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_CODE);
            }

            Cust newCust = new Cust
            {
                CustFullName = request.CustFullName,
                Dob = request.Dob,
                BankName = request.BankName,
                BankBranch = request.BankBranch,
                BankAccountNo = request.BankAccountNo,
                IdNo = request.IdNo,
                Gender = request.Gender,
                IsMarried = request.IsMarried,
                RefIdentityTypeId = request.RefIdentityTypeId,
                Cust_Wishlists = new List<Wishlist>()
            };

            foreach (WishlistObj wishlistObj in request.ListWishlist)
            {
                Wishlist newWishlist = new Wishlist
                {
                    CustId = newCust.CustId,
                    ProductId = wishlistObj.ProductId
                };
                newCust.Cust_Wishlists.Add(newWishlist);
            }

            await repository.AddAsync(newCust);
            await repository.SaveChangesAsync();

            //Code Here Integration
            ResAddCustAndWishlistObj custdata = new ResAddCustAndWishlistObj
            {
                CustId = newCust.CustId,
                CustFullName = newCust.CustFullName,
                Dob = newCust.Dob,
                BankName = newCust.BankName,
                BankBranch = newCust.BankBranch,
                BankAccountNo = newCust.BankAccountNo,
                IdNo = newCust.IdNo,
                Gender = newCust.Gender,
                IsMarried = newCust.IsMarried,
                RefIdentityTypeId = newCust.RefIdentityTypeId,
                ListWishlist = newCust.Cust_Wishlists
                               .Select(x => new WishListObj
                               {
                                   CustId = x.CustId,
                                   ProductId = x.ProductId
                               }).ToList()
            };

            await iIntegrationService.SendToRabbitMqDirectForTrxLogging(
              CommonConstant.INTEGRATION_MAPPING_CODE_SEND_CUST_DATA,
              iConfiguration[CommonConstant.SEND_CUST_DATA_EXCHANGE_NAME], iConfiguration[CommonConstant.SEND_CUST_DATA_ROUTE_KEY],
              new IntegrationRabbitMqHandlerObj()
              {
                  Payload = JsonConvert.SerializeObject(custdata, Formatting.None,
                      new JsonSerializerSettings()
                      {
                          ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                      }),
                  IntegrationMapCode = CommonConstant.INTEGRATION_MAPPING_CODE_SEND_CUST_DATA,
                  SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
                  TrxNo = Guid.NewGuid().ToString()
              });
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddCustAndWishlistFanout(ReqAddCustAndWishlistObj request)
        {
            ReqByIdNoObj reqByIdNo = new ReqByIdNoObj
            {
                IdNo = request.IdNo
            };

            Cust existingCust = await iCustTrObService.GetCustByCustIdNo(reqByIdNo);
            if (existingCust != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_CODE);
            }

            Cust newCust = new Cust
            {
                CustFullName = request.CustFullName,
                Dob = request.Dob,
                BankName = request.BankName,
                BankBranch = request.BankBranch,
                BankAccountNo = request.BankAccountNo,
                IdNo = request.IdNo,
                Gender = request.Gender,
                IsMarried = request.IsMarried,
                RefIdentityTypeId = request.RefIdentityTypeId,
                Cust_Wishlists = new List<Wishlist>()
            };

            foreach (WishlistObj wishlistObj in request.ListWishlist)
            {
                Wishlist newWishlist = new Wishlist
                {
                    CustId = newCust.CustId,
                    ProductId = wishlistObj.ProductId
                };
                newCust.Cust_Wishlists.Add(newWishlist);
            }



            //Code Here Integration
            ResAddCustAndWishlistObj custdata = new ResAddCustAndWishlistObj
            {
                CustId = newCust.CustId,
                CustFullName = newCust.CustFullName,
                Dob = newCust.Dob,
                BankName = newCust.BankName,
                BankBranch = newCust.BankBranch,
                BankAccountNo = newCust.BankAccountNo,
                IdNo = newCust.IdNo,
                Gender = newCust.Gender,
                IsMarried = newCust.IsMarried,
                RefIdentityTypeId = newCust.RefIdentityTypeId,
                ListWishlist = newCust.Cust_Wishlists
                               .Select(x => new WishListObj
                               {
                                   CustId = x.CustId,
                                   ProductId = x.ProductId
                               }).ToList()
            };

            await iIntegrationService.SendToRabbitMqFanoutForTrxLogging(
              iConfiguration[CommonConstant.SEND_CUST_DATA_ROUTE_KEY], "ex.sendcustdata.fanout",
              new IntegrationRabbitMqHandlerObj()
              {
                  Payload = JsonConvert.SerializeObject(custdata, Formatting.None,
                      new JsonSerializerSettings()
                      {
                          ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                      }),
                  IntegrationMapCode = "SEND_CUST_DATA_TEST_FANOUT_JELVIN",
                  SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
                  TrxNo = "TEST-JELVIN-TRX-NO"
              });
        }

        [Decorate(typeof(TransactionHandler))]

        public async Task AddCustAndWishlistFromIntegration(ReqAddCustAndWishlistObj request)
        {
            Console.WriteLine(request);

            try
            {
                Console.WriteLine("Berhasil masuk interface AddCustAndWishlistFromIntegration ");
                Cust custData = new Cust();
                ReqByIdNoObj reqByIdNo = new ReqByIdNoObj
                {
                    IdNo = request.IdNo
                };

                custData = await iCustTrObService.GetCustByCustIdNo(reqByIdNo);

                if (custData != null)
                {
                    custData.CustFullName = request.CustFullName;
                    custData.Dob = request.Dob;
                    custData.BankName = request.BankName;
                    custData.BankBranch = request.BankBranch;
                    custData.BankAccountNo = request.BankAccountNo;
                    custData.Gender = request.Gender;
                    custData.IsMarried = request.IsMarried;
                    custData.RefIdentityTypeId = request.RefIdentityTypeId;

                    // --- FIXED: Update Wishlist dengan aman ---
                    // Hapus semua wishlist lama di DB
                    foreach (var currentWishList in custData.Cust_Wishlists)
                    {
                        repository.Remove(currentWishList);
                    }


                    foreach (WishlistObj wishlistObj in request.ListWishlist)
                    {
                        Wishlist newWishlist = new Wishlist
                        {
                            CustId = custData.CustId,
                            ProductId = wishlistObj.ProductId
                        };
                        custData.Cust_Wishlists.Add(newWishlist);
                    }
                }
                else
                {
                    custData = new Cust
                    {
                        CustFullName = request.CustFullName,
                        Dob = request.Dob,
                        BankName = request.BankName,
                        BankBranch = request.BankBranch,
                        BankAccountNo = request.BankAccountNo,
                        IdNo = request.IdNo,
                        Gender = request.Gender,
                        IsMarried = request.IsMarried,
                        RefIdentityTypeId = request.RefIdentityTypeId,
                        Cust_Wishlists = new List<Wishlist>()
                    };

                    foreach (WishlistObj wishlistObj in request.ListWishlist)
                    {
                        Wishlist newWishlist = new Wishlist
                        {
                            ProductId = wishlistObj.ProductId
                        };
                        custData.Cust_Wishlists.Add(newWishlist);
                    }

                    await repository.AddAsync(custData);
                }

                await repository.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                throw;
            }
        }

>>>>>>> Development-Integration
    }
}


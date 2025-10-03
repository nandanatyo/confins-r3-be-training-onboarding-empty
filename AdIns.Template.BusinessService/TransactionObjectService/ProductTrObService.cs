using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Response.Product;
using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.Common;
using AdIns.Exp.ExceptionCustomType;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class ProductTrObService : BaseService, IProductTrObService
    {
        private readonly TemplateContext context;

        public ProductTrObService (TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<Product> GetProductByProductId (ReqByIdObj req)
        {
            Product product = context.Product.Where(x => x.ProductId == req.Id).FirstOrDefaultAsync().Result;

            return product;
        }

        public async Task<Product> GetProductByProductCode(ReqByCodeObj req)
        {
            Product product = context.Product.Where(x => x.ProductCode == req.Code).FirstOrDefaultAsync().Result;

            return product;
        }

        public async Task<ResListProductByCategoryID> GetListProductByCategoryId(ReqByIdObj req)
        {
            ResListProductByCategoryID res = new ResListProductByCategoryID();
            res.ListProductByCategoryIdObj = (from p in context.Product
                               where p.CategoryId == req.Id
                               select new ProductObj
                               {
                                   ProductId = p.ProductId,
                                   ProductCode = p.ProductCode,
                                   ProductName = p.ProductName,
                                   CategoryId = p.CategoryId

                               }).ToList();
            return res;
        }

        public async Task<ResListProductByCategoryID> GetAllProducts()
        {
            ResListProductByCategoryID res = new ResListProductByCategoryID();

            res.ListProductByCategoryIdObj = (from p in context.Product
                                              join c in context.Category on p.CategoryId equals c.CategoryId
                                              select new ProductObj
                                              {
                                                  ProductId = p.ProductId,
                                                  ProductCode = p.ProductCode,
                                                  ProductName = p.ProductName,
                                                  Price = p.Price,
                                                  Stock = p.Stock,
                                                  CategoryId = p.CategoryId,
                                                  CategoryName = c.CategoryName,
                                                  IsParent = c.IsParent,
                                                  ParentId = c.ParentId,
                                              }).ToList();

            return res;
        }

        public async Task<ResListCustObj> GetAllCustDataByRefIdentityTypeId(ReqByIdObj req)
        {
            ResListCustObj res = new ResListCustObj();
            res.ListCustObj = (from c in context.Cust
                               where c.RefIdentityTypeId == req.Id
                               select new CustObj
                               {
                                   CustId = c.CustId,
                                   CustFullName = c.CustFullName,
                                   Dob = c.Dob,
                                   IdNo = c.IdNo,
                                   Gender = c.Gender,
                                   IsMarried = c.IsMarried,
                                   RefIdentityTypeId = c.RefIdentityTypeId
                               }).ToList();
            return res;
        }

        //public async Task<ResCheckStockObj> CheckProductStock(ReqByIdObj req)
        //{
        //    List<OrderD> orderDetails = await context.OrderD
        //        .Where(o => o.OrderHId == req.Id)
        //        .ToListAsync();

        //    if (!orderDetails.Any())
        //        throw new AdInsCustomException(ExceptionConstant.ORDER_DETAIL_NOT_FOUND);

        //    bool isAllStockAvailable = true;

        //    foreach (OrderD detail in orderDetails)
        //    {
        //        Product product = await context.Product
        //            .FirstOrDefaultAsync(p => p.ProductId == detail.ProductId);

        //        if (product == null || detail.Qty > product.Stock)
        //        {
        //            isAllStockAvailable = false;
        //            break;
        //        }
        //    }

        //    ResCheckStockObj response = new ResCheckStockObj
        //    {
        //        IsStockAvailable = isAllStockAvailable
        //    };

        //    response.OrderStat = isAllStockAvailable ? CommonConstant.ORD_STAT_ORDER_DELIVERED : CommonConstant.ORD_STAT_CANCELED;
        //    response.Notes = isAllStockAvailable ? CommonConstant.ORD_NOTES_ORDER_DELIVERED : CommonConstant.ORD_NOTES_CANCELED_STOCK;

        //    return response;
        //}
        public async Task<ResListOrderDetailByOrderNoObj> GetOrderDetailByOrderNo(ReqByCodeObj req)
        {
            ResListOrderDetailByOrderNoObj res = new ResListOrderDetailByOrderNoObj();

            res.ListOrderDetailByOrderNo = (from o in context.OrderD
                                                       join p in context.Product on o.ProductId equals p.ProductId
                                                       join oh in context.OrderH on o.OrderHId equals oh.OrderHId
                                                       where oh.OrderNo == req.Code
                                                       select new OrderDetailObj
                                                       {
                                                           ProductName = p.ProductName,
                                                           Price = p.Price,
                                                           Qty = o.Qty,
                                                           Subtotal = o.Subtotal,
                                                       }).ToList();

            return res;
        }

        public async Task<ResCheckStockObj> CheckProductStock(ReqByIdObj req)
        {
            List<OrderD> orderDetails = await context.OrderD
                .Where(o => o.OrderHId == req.Id)
                .ToListAsync();

            if (!orderDetails.Any())
                throw new AdInsCustomException(ExceptionConstant.ORDER_DETAIL_NOT_FOUND);

            bool isAllStockAvailable = true;

            foreach (OrderD detail in orderDetails)
            {
                Product product = await context.Product
                    .FirstOrDefaultAsync(p => p.ProductId == detail.ProductId);

                if (product == null || detail.Qty > product.Stock)
                {
                    isAllStockAvailable = false;
                    break;
                }
            }

            ResCheckStockObj response = new ResCheckStockObj
            {
                IsStockAvailable = isAllStockAvailable
            };

            return response;
        }


    }
}

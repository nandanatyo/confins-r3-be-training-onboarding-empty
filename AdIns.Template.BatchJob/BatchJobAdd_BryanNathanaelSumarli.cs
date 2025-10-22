using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.Interface.TransactionService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BatchJob
{
    public class BatchJobAdd_BryanNathanaelSumarli : IJob
    {
        public string JobCode { get; set; }
        private IShippingTrService iShippingTrService;

        public BatchJobAdd_BryanNathanaelSumarli(IShippingTrService iShippingTrService)
        {
            JobCode = "JobAddShipping_BryanNathanaelSumarli";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            Console.WriteLine("Masuk ke Add Shipping Job");
            JobResultInfo ret = new JobResultInfo();

            long orderHId = Convert.ToInt64(context.Parameters.Where(x => x.ParamKey == "OrderHId").Select(y => y.ParamValue).FirstOrDefault());
            string custFullName = context.Parameters.Where(x => x.ParamKey == "CustFullName").Select(y => y.ParamValue).FirstOrDefault();
            string shippingStatFromParam = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(y => y.ParamValue).FirstOrDefault();

            Console.WriteLine("orderHId : " + Convert.ToString(orderHId));
            Console.WriteLine("cust full name : " + custFullName);
            Console.WriteLine("shippingStatFromParam : " + shippingStatFromParam);


            ReqAddShippingObj reqAddShippingObj = new ReqAddShippingObj()
            {
                OrderHId = orderHId,
                CustFullName = custFullName,
                ShippingStat = shippingStatFromParam
            };

            try
            {
                iShippingTrService.AddShipping(reqAddShippingObj).Wait();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error while executing Add Shipping with exception : " + ex.Message);
                throw new Exception(ex.StackTrace);
            }

            Console.WriteLine("Finish Add Shipping Job");
            return ret;
        }
    }
}

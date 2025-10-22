using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.Interface.TransactionService;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BatchJob
{
    public class BatchJobAdd_Shannon : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobAdd_Shannon(IShippingTrService iShippingTrService)
        {
            JobCode = "JobAddShipping";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            JobResultInfo resp = new JobResultInfo();
            Console.WriteLine("Masuk Batch Job Add");
            try
            {
                Console.WriteLine("Masuk ke Job Add Shipping");
                string shippingStatFromParam = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(x => x.ParamValue).FirstOrDefault();
              
                string custFullNameFromParam = context.Parameters.Where(x => x.ParamKey == "OrderHId").Select(x => x.ParamValue).FirstOrDefault();

                string orderHIdStr = context.Parameters.Where(x => x.ParamKey == "OrderHId").Select(x => x.ParamValue).FirstOrDefault();

                long orderHIdFromParam = 0;
                if (!string.IsNullOrWhiteSpace(orderHIdStr))
                {
                    long.TryParse(orderHIdStr, out orderHIdFromParam);
                }

                ReqAddShippingObj reqAddShippingObj = new ReqAddShippingObj()
                {
                    OrderHId = orderHIdFromParam,
                    CustFullName = custFullNameFromParam,
                    ShippingStat = shippingStatFromParam
                };
                iShippingTrService.AddShippingForBatch(reqAddShippingObj).Wait();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Masuk ke Catch Add Shipping");
                resp.ResultNote = ex.Message;
                Console.WriteLine(ex.Message);
                throw;
            }
            Console.WriteLine("Done Job Add Shipping");
            return resp;
        }
    }
}

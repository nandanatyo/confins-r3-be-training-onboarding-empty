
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
    public class BatchJobTest : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobTest(IShippingTrService iShippingTrService)
        {
            JobCode = "JobAddShipping";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            Console.WriteLine("Masuk ke Add Shipping Job");
            JobResultInfo ret = new JobResultInfo();
            try
            {
                long orderHId = long.Parse(context.Parameters.Where(x => x.ParamKey == "OrderHId").Select(x => x.ParamValue).FirstOrDefault());
                string custFullName = context.Parameters.Where(x => x.ParamKey == "CustFullName").Select(x => x.ParamValue).FirstOrDefault();
                string shippingStat = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(x => x.ParamValue).FirstOrDefault();

                Console.WriteLine($"{orderHId}");
                Console.WriteLine($"{custFullName}");
                Console.WriteLine($"{shippingStat}");

                ReqAddShippingObj reqAddShippingObj = new ReqAddShippingObj()
                {
                    OrderHId = orderHId,
                    CustFullName = custFullName,
                    ShippingStat = shippingStat
                };
                iShippingTrService.AddShippingForBatch(reqAddShippingObj).Wait();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Masuk ke Catch Add Shipping");
                ret.ResultNote = ex.Message;
                throw;
            }
            Console.WriteLine("Done JobAddShipping");
            return ret;
        }
    }


}

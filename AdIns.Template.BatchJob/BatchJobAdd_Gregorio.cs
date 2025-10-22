using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Template.Interface.TransactionService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BatchJob
{
    public class BatchJobAdd_Gregorio : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobAdd_Gregorio(IShippingTrService iShippingTrService)
        {
            JobCode = "JobAddShipping_Gregorio";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            JobResultInfo result = new JobResultInfo();

            try
            {
                long OrderHId = long.TryParse(
                    context.Parameters
                        .Where(x => x.ParamKey == "OrderHId")
                        .Select(x => x.ParamValue).FirstOrDefault(),
                        out long OrderId
                )
                    ? OrderId
                    : throw new Exception("Parameter OrderHId Not Found!");
                string CustFullName = context.Parameters
                    .Where(x => x.ParamKey == "CustFullName")
                    .Select(x => x.ParamValue).FirstOrDefault()
                    ?? throw new Exception("Parameter CustFullName Not Found!");
                string ShippingStat = context.Parameters
                    .Where(x => x.ParamKey == "ShippingStat")
                    .Select(x => x.ParamValue).FirstOrDefault()
                    ?? throw new Exception("Parameter ShippingStat Not Found!");

                Console.WriteLine($"OrderHId: {OrderHId}, CustFullName: {CustFullName}, ShippingStat: {ShippingStat}");

                iShippingTrService.AddShipping(
                    request: new()
                    {
                        OrderHId = OrderHId,
                        CustFullName = CustFullName,
                        ShippingStat = ShippingStat
                    }
                ).Wait();

                Console.WriteLine("Add Shipping Success");
            }
            catch (Exception ex)
            {
                result.ResultNote = ex.Message;
                Console.WriteLine("failed");
                throw;
            }

            Console.WriteLine("Done Job Add Shipping - Gregorio");
            return result;

        }
    }
}


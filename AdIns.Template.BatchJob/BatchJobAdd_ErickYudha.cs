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
    public class BatchJobAdd_ErickYudha : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobAdd_ErickYudha(IShippingTrService iShippingTrService)
        {
            JobCode = "JobAddShipping_ErickYudha";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            var resp = new JobResultInfo();
            Console.WriteLine("JobAddShipping_ErickYudha > Job Started");

            try
            {
                Console.WriteLine("JobAddShipping_ErickYudha > Retrieving Parameters...");
                Dictionary<string, string> parameters = context.Parameters
                    .ToDictionary(p => p.ParamKey, p => p.ParamValue, StringComparer.OrdinalIgnoreCase);

                if (!parameters.TryGetValue("OrderHId", out string orderHIdStr) || !long.TryParse(orderHIdStr, out long orderHId))
                    throw new ArgumentException("Invalid or missing parameter: OrderHId");

                parameters.TryGetValue("CustFullName", out string custFullName);
                parameters.TryGetValue("ShippingStat", out string shippingStat);

                Console.WriteLine("JobAddShipping_ErickYudha > Adding Shipping Record...");

                iShippingTrService.AddShipping(new ReqAddShippingObj
                {
                    OrderHId = orderHId,
                    CustFullName = custFullName,
                    ShippingStat = shippingStat
                }).Wait();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"JobAddShipping_ErickYudha > Error Occurred: {ex.Message}");
                resp.ResultNote = ex.Message;
                throw;
            }

            Console.WriteLine("JobAddShipping_ErickYudha > Job Ended");
            return resp;
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.Interface.TransactionService;

namespace AdIns.Template.BatchJob
{
    public class BatchJobAdd_AnastasiaAgustine : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService shippingTrService;

        public BatchJobAdd_AnastasiaAgustine(IShippingTrService shippingTrService)
        {
            JobCode = "JobAddShipping_AnastasiaAgustine";
            this.shippingTrService = shippingTrService;
        }
        public JobResultInfo Execute(JobExecutionContext context)
        {
            JobResultInfo result = new JobResultInfo();
            Console.WriteLine("Masuk JobAddShipping_AnastasiaAgustine");

            try
            {
                Console.WriteLine("Masuk try");

                // logic
                ReqAddShippingObj reqAddShipping = new ReqAddShippingObj();
                long orderHId = long.TryParse(context.Parameters
                    .Where(x => x.ParamKey == "orderHId").Select(x => x.ParamValue).FirstOrDefault(), out var paramOrderHId) 
                    ? paramOrderHId : throw new Exception("Could not find orderHId in param!");
                string custFullName = context.Parameters
                    .Where (x => x.ParamKey == "custFullName").Select (x => x.ParamValue).FirstOrDefault() ?? throw new Exception("Could not find custFullName in param!");
                string shippingStat = context.Parameters
                    .Where (x => x.ParamKey == "shippingStat").Select (x => x.ParamValue).FirstOrDefault() ?? throw new Exception("Could not find shippingStat in param!");

                reqAddShipping.OrderHId = orderHId;
                reqAddShipping.CustFullName = custFullName;
                reqAddShipping.ShippingStat = shippingStat;

                shippingTrService.AddShippingForBatch(reqAddShipping);

                result.ResultNote = "Success add shipping";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Masuk catch - " + ex.Message);
                result.ResultNote = ex.Message;
                throw;
            }

            Console.WriteLine("Done JobAddShipping_AnastasiaAgustine");
            return result;
        }
    }
}

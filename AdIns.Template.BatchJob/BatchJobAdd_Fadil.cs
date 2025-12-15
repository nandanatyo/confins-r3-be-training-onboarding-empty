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
    public class BatchJobAdd_Fadil : IJob
    {
        public string JobCode { get; set; }
        public Int64 orderHId { get; set; }
        public string custFullName { get; set; }
        public string shippingStat { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobAdd_Fadil(IShippingTrService iShippingTrService)
        {
            JobCode = "JobAddShipping_Fadil";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            JobResultInfo resp = new JobResultInfo();
            Console.WriteLine("Start Executing Job");
            try
            {
                Console.WriteLine("Try Executing Job");
                orderHId = Convert.ToInt64(context.Parameters.Where(x => x.ParamKey == "orderHId").Select(y => y.ParamValue).FirstOrDefault());
                custFullName = context.Parameters.Where(x => x.ParamKey == "custFullName").Select(y => y.ParamValue).FirstOrDefault();
                shippingStat = context.Parameters.Where(x => x.ParamKey == "shippingStat").Select(y => y.ParamValue).FirstOrDefault();
                ReqAddShippingObj req = new ReqAddShippingObj()
                {
                    OrderHId = orderHId,
                    CustFullName = custFullName,
                    ShippingStat = shippingStat
                };
                iShippingTrService.AddOrderShipping(req).Wait();
                resp.ResultNote = "Success Add Shipping";
                Console.WriteLine("Finish Executing Job");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error On Executing Job : " + ex.Message);
                resp.ResultNote = ex.Message;
                throw;
            }
            return resp;
        }
    }
}

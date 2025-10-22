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
    public class BatchJobAdd_JasonSantanaHidajat: IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobAdd_JasonSantanaHidajat(IShippingTrService iShippingTrService)
        {
            JobCode = "JobAddShipping_JasonSantanaHidajat";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            JobResultInfo res = new JobResultInfo();
            Console.WriteLine("Masuk Job Add Shipping Jason Santana Hidajat");
            try
            {
                Console.WriteLine("Masuk Job Shipping - Jason");
                long orderHId = context.Parameters.Where(x => x.ParamKey == "OrderHId").Select(x => long.Parse(x.ParamValue)).FirstOrDefault();
                string custName = context.Parameters.Where(x => x.ParamKey == "CustFullName").Select(x => x.ParamValue).FirstOrDefault();
                string shippingStat = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(x => x.ParamValue).FirstOrDefault();

                ReqAddShippingObj req = new ReqAddShippingObj()
                {
                    OrderHId = orderHId,
                    CustFullName = custName,
                    ShippingStat = shippingStat
                };
                iShippingTrService.AddShippingForBatch(req);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Masuke ke Catch");
                res.ResultNote = ex.Message;
            }
            Console.WriteLine("Done Job Shipping - Jason");
            return res;
        }
    }
}

using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.Interface.TransactionService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BatchJob
{
    public class BatchJobAdd_MichaelRichardo : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobAdd_MichaelRichardo(IShippingTrService iShippingTrService)
        {
            JobCode = "JobAddShipping_MichaelRichardo";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            Console.WriteLine("Masuk Job Add Shipping Michael Richardo");

            JobResultInfo res = new();
            try
            {
                long orderHId = long.Parse(context.Parameters.Where(x => x.ParamKey == "OrderHId").Select(y => y.ParamValue).First());
                string? custFullName = context.Parameters.Where(x => x.ParamKey == "CustFullName").Select(y => y.ParamValue).FirstOrDefault();
                string? shippingStat = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(y => y.ParamValue).FirstOrDefault();

                ReqAddShippingObj reqObj = new()
                {
                    OrderHId = orderHId,
                    CustFullName = custFullName,
                    ShippingStat = shippingStat
                };
                Console.WriteLine("Add Shipping");
                iShippingTrService.AddShipping(reqObj).Wait();
            }
            catch (Exception ex)
            {
                res.ResultNote = ex.Message;
                throw new AdInsCustomException(ex.Message, "999");
            }
            Console.WriteLine("Done Job Add Shipping Michael Richardo");

            return res;
        }
    }
}

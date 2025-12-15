using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.Interface.TransactionService;

namespace AdIns.Template.BatchJob
{
    public class JobAddShipping_VeniciaSetiani : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public JobAddShipping_VeniciaSetiani(IShippingTrService iShippingTrService)
        {
            JobCode = "JobAddShipping_VeniciaSetiani";
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            Console.WriteLine("Masuk Job Add Shipping");

            JobResultInfo ret = new();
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
                iShippingTrService.AddShipping(reqObj).Wait();
            }
            catch (Exception ex)
            {
                ret.ResultNote = ex.Message;
                throw new AdInsCustomException(ex.Message, "999");
            }
            Console.WriteLine("Done Job Add Shipping");
            return ret;
        }

    }
}

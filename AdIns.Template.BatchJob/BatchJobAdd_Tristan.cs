using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.Interface.TransactionService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BatchJob
{
    public class BatchJobAdd_Tristan : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobAdd_Tristan(IShippingTrService iShippingTrService)
        {
            JobCode = "JobAddShipping_Tristan";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            Console.WriteLine("Start Job Add Shipping Tristan");
            JobResultInfo res = new JobResultInfo();
            try
            {
                long orderHId = context.Parameters.Where(x => x.ParamKey == "orderHId").Select(y => long.Parse(y.ParamValue)).FirstOrDefault();
                string custFullName = context.Parameters.Where(x => x.ParamKey == "custFullName").Select(y => y.ParamValue).FirstOrDefault();
                string shippingStat = context.Parameters.Where(x => x.ParamKey == "shippingStat").Select(y => y.ParamValue).FirstOrDefault();

                ReqAddShippingObj req = new ReqAddShippingObj()
                {
                    OrderHId = orderHId,
                    CustFullName = custFullName,
                    ShippingStat = shippingStat
                };

                iShippingTrService.AddShipping(req).Wait();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Add Shipping Tristan:");
                res.ResultNote = ex.Message;
                throw new AdInsCustomException(ex.Message, CommonConstant.ERROR_MESSAGE);
            }
            Console.WriteLine("Done Job Add Shipping Tristan");
            return res;
        }

    }
}

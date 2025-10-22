using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.Interface.TransactionService;
using Amazon.Runtime;
using Castle.Components.DictionaryAdapter.Xml;
using Org.BouncyCastle.Ocsp;

namespace AdIns.Template.BatchJob
{
    public class BatchJobAdd_kevinChayadi : IJob
    {
        public string JobCode { get; set; }

        private readonly IShippingTrService ishippingTrService;

        public BatchJobAdd_kevinChayadi(IShippingTrService ishippingTrService)
        {
            JobCode = "JobUpdateShipping_KevinChayadi";
            this.ishippingTrService = ishippingTrService;
        }
        public JobResultInfo Execute(JobExecutionContext context)
        {
            JobResultInfo res = new JobResultInfo();

            try
            {

                Console.WriteLine("start job");
                long orderHId = Convert.ToInt64(context.Parameters.Where(x => x.ParamKey == "OrderHId").Select(x => x.ParamValue).FirstOrDefault());

                string custFullName = context.Parameters.Where(x => x.ParamKey == "CustFullName").Select(x => x.ParamValue).FirstOrDefault();

                string shippingStat = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(x => x.ParamValue).FirstOrDefault();

                ReqAddShippingObj req = new ReqAddShippingObj()
                {
                    OrderHId = orderHId,
                    CustFullName = custFullName,
                    ShippingStat = shippingStat
                };

                ishippingTrService.AddShipping(req).Wait();
                res.ResultNote = "success";
            }
            catch (Exception ex)
            {
                Console.WriteLine("catch session");
                res.ResultNote = ex.Message;
                throw;
            }
            Console.WriteLine("job ended");
            return res;
        }
    }
}

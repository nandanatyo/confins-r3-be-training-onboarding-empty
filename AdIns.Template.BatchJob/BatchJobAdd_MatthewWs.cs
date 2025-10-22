using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Core.Service;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BatchJob
{
    public class BatchJobAdd_MatthewWs : IJob
    {
        #region IJob, Public & Private Members
        public string JobCode { get; set; }

        public long OrderHId { get; set; }
        public string CustFullName { get; set; }
        public string ShippingStat { get; set; }

        private readonly IShippingTrService shippingTrService;
        #endregion

        #region Constructor
        public BatchJobAdd_MatthewWs(IShippingTrService iShippingTrService)
        {
            this.JobCode = "JobAddShipping_MatthewWs";
            this.shippingTrService = iShippingTrService;
        }
        #endregion

        #region IJob Method
        public JobResultInfo Execute(JobExecutionContext context)
        {
            JobResultInfo ret = new JobResultInfo();
            try
            {
                OrderHId = long.TryParse(context.Parameters.FirstOrDefault(x => x.ParamKey == "OrderHId")?.ParamValue, out long parsedId)
                    ? parsedId
                    : throw new AdInsCustomException("OrderHId is null");

                CustFullName = context.Parameters
                    .Where(x => x.ParamKey == "CustFullName")
                    .Select(y => y.ParamValue).FirstOrDefault()
                    ?? throw new AdInsCustomException("CustFullName is null");

                ShippingStat = context.Parameters
                    .Where(x => x.ParamKey == "ShippingStat")
                    .Select(y => y.ParamValue).FirstOrDefault()
                    ?? throw new AdInsCustomException("ShippingStat is null");

                ReqAddShippingObj req = new ReqAddShippingObj
                {
                    OrderHId = OrderHId,
                    CustFullName = CustFullName,
                    ShippingStat = ShippingStat
                };
                shippingTrService.AddShipping(req).Wait();

                ret.ResultNote = "Success";

            } catch (Exception ex)
            {
                ret.ResultNote = ex.Message;
                throw new AdInsCustomException(ex.Message);
            }
            return ret;

        }
        #endregion
    }
}

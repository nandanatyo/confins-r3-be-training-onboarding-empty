using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.Interface.TransactionService;

namespace AdIns.Template.BatchJob
{
    public class BatchJobAdd_Steven : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobAdd_Steven(IShippingTrService iShippingTrService)
        {
            JobCode = "JobAddShipping_Steven";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            JobResultInfo resp = new JobResultInfo();
            Console.WriteLine("Masuk JobAddShipping_Steven");
            try
            {
                Console.WriteLine("Masuk proses JobAddShipping_Steven");

                long orderHIdFromParam;
                long.TryParse(context.Parameters.Where(x => x.ParamKey == "OrderHId").Select(x => x.ParamValue).FirstOrDefault(), out orderHIdFromParam);
                string custFullNameFromParam = context.Parameters.Where(x => x.ParamKey == "CustFullName").Select(x => x.ParamValue).FirstOrDefault();
                string shippingStatFromParam = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(x => x.ParamValue).FirstOrDefault();

                Console.WriteLine("cek param data JobAddShipping_Steven: orderHIdFromParam: " + orderHIdFromParam + ", custFullNameFromParam: " + custFullNameFromParam + ", shippingStatFromParam: " + shippingStatFromParam);

                ReqAddShippingObj reqAddShippingObj = new ReqAddShippingObj()
                {
                    OrderHId = orderHIdFromParam,
                    CustFullName = custFullNameFromParam,
                    ShippingStat = shippingStatFromParam
                };
                iShippingTrService.AddShippingForBatch(reqAddShippingObj).Wait();

                resp.ResultNote = "Success proses JobAddShipping_Steven";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Masuk catch JobAddShipping_Steven");
                resp.ResultNote = ex.Message;
                throw;
            }
            Console.WriteLine("Done JobAddShipping_Steven");
            return resp;
        }
    }
}

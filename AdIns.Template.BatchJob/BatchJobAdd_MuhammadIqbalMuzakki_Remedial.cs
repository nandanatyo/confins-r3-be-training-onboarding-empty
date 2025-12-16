using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.Interface.TransactionService;

namespace AdIns.Template.BatchJob
{
    public class BatchJobAdd_MuhammadIqbalMuzakki_Remedial : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobAdd_MuhammadIqbalMuzakki_Remedial(IShippingTrService iShippingTrService)
        {
            JobCode = "JobAddShipping_MuhammadIqbalMuzakki_Remedial";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            JobResultInfo ret = new JobResultInfo();

            Console.WriteLine("Masuk Job Add Shipping Muhammad Iqbal Muzakki Remedial");

            try
            {
                Console.WriteLine("Masuk try Job Add Shipping Muhammad Iqbal Muzakki Remedial");

                long orderHId = long.TryParse(
                                    context.Parameters
                                    .FirstOrDefault(x => x.ParamKey == "orderHID")?.ParamValue,
                                out var parsed
                                ) ? parsed : throw new AdInsCustomException("Please add param orderHID!");

                string custFullName = context.Parameters
                                        .Where(x => x.ParamKey == "custFullName")
                                        .Select(y => y.ParamValue).FirstOrDefault() ?? throw new AdInsCustomException("Please add param custFullName!");

                string shippingStat = context.Parameters
                                        .Where(x => x.ParamKey == "shippingStat")
                                        .Select(y => y.ParamValue).FirstOrDefault() ?? throw new AdInsCustomException("Please add param shippingStat!");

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
                Console.WriteLine("Error Job Add Shipping Muhammad Iqbal Muzakki Remedial");
                Console.WriteLine(ex.Message);
                ret.ResultNote = ex.Message;
                throw;
            }

            Console.WriteLine("Success Job Add Shipping Muhammad Iqbal Muzakki Remedial");
            return ret;
        }
    }
}

using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Interface.TransactionService;

namespace AdIns.Template.BatchJob
{
    public class BatchJobUpdateShipping_MuhammadIqbalMuzakki_Remedial : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobUpdateShipping_MuhammadIqbalMuzakki_Remedial(IShippingTrService iShippingTrService)
        {
            JobCode = "JobUpdateShipping_MuhammadIqbalMuzakki_Remedial";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            Console.WriteLine("Masuk Job Update Shipping Muhammad Iqbal Muzakki Remedial");
            JobResultInfo ret = new JobResultInfo();

            try
            {
                Console.WriteLine("Masuk Try Job Update Shipping Muhammad Iqbal Muzakki Remedial");

                string shippingStatFromParam = context.Parameters
                                                    .Where(x => x.ParamKey == "ShippingStat")
                                                    .Select(y => y.ParamValue).FirstOrDefault() ?? throw new AdInsCustomException("Please add param ShippingStat!");

                Console.WriteLine($"Param shipping status: {shippingStatFromParam}");

                iShippingTrService.UpdateShippingStats(shippingStatFromParam).Wait();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Job Update Shipping Muhammad Iqbal Muzakki Remedial");
                Console.Write(ex.Message);
                ret.ResultNote = ex.Message;
                throw;
            }

            Console.WriteLine("Success Job Update Shipping Muhammad Iqbal Muzakki");
            return ret;
        }
    }
}

namespace AdIns.Template.BusinessService.TransactionService
{
    internal class IntegrationRabbitMqHandlerObj
    {
        public IntegrationRabbitMqHandlerObj()
        {
        }

        public string Payload { get; set; }
        public string IntegrationMapCode { get; set; }
        public string SystemFrom { get; set; }
        public string TrxNo { get; set; }
    }
}
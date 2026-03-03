using Microsoft.Extensions.Configuration;

namespace AdIns.Template.Common
{
    public static class ErrorMessageProvider
    {
        private static readonly IConfiguration _config;

        static ErrorMessageProvider()
        {
            var builder = new ConfigurationBuilder()
                .AddJsonFile("ErrorMessage.json");

            _config = builder.Build();
        }

        public static (string ErrorCode, string ErrorMessage) GetError(string key)
        {
            var section = _config.GetSection($"ErrorList:{key}");

            return (
                section["ErrorCode"],
                section["ErrorMessage"]
            );
        }
    }
}
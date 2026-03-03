using AdIns.Template.Common;
using AdIns.Template.Common.Exceptions;
using Microsoft.AspNetCore.Http;
using System;
using System.Text.Json;
using System.Threading.Tasks;
using AdIns.Template.Common.Exceptions;
using AdIns.Template.Common;

namespace AdIns.Template.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (BusinessException ex)
            {
                var error = ErrorMessageProvider.GetError(ex.ErrorKey);

                context.Response.StatusCode = int.Parse(error.ErrorCode);
                context.Response.ContentType = "application/json";

                var response = new
                {
                    errorCode = ex.ErrorKey,
                    errorMessage = error.ErrorMessage
                };

                await context.Response.WriteAsync(
                    JsonSerializer.Serialize(response));
            }
            catch (Exception)
            {
                context.Response.StatusCode = 500;
                context.Response.ContentType = "application/json";

                var response = new
                {
                    errorCode = "INTERNAL_SERVER_ERROR",
                    errorMessage = "Internal Server Error"
                };

                await context.Response.WriteAsync(
                    JsonSerializer.Serialize(response));
            }
        }
    }
}
using System.Threading.Tasks;

namespace RepositoryPatternSherKhan.Middleware
{
    public class ExceptionMiddleware
    {
        RequestDelegate requestDelegate;
        ILogger<ExceptionMiddleware> logger;

        public ExceptionMiddleware(RequestDelegate requestDelegate, ILogger<ExceptionMiddleware> logger)
        {
            this.requestDelegate = requestDelegate;
            this.logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await requestDelegate(context);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unhandled exception occurred.");
                context.Response.StatusCode = 500;
                await context.Response.WriteAsync("Something went wrong.");
            }

        }
    }
}

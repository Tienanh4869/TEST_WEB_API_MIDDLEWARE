using Microsoft.AspNetCore.Mvc;
using TEST_WEB_API.Models;

namespace TEST_WEB_API.Middleware
{
    // Middleware xử lý ngoại lệ toàn cục.
    // Mục đích: bắt mọi exception chưa được bắt ở các tầng trên, log lỗi và trả về response chuẩn (JSON).
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        // Inject RequestDelegate để chuyển tiếp request và ILogger để ghi log lỗi
        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        // Phương thức trung tâm của middleware; được gọi cho mỗi request.
        // Nếu _next(context) ném exception thì sẽ bị catch ở đây.
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Tiếp tục pipeline
                await _next(context);
            }
            catch (Exception ex)
            {
                // Ghi log chi tiết lỗi cho dev/ops (không trả stacktrace trực tiếp cho client).
                _logger.LogError(ex, "Unhandled exception");

                // Tạo ProblemDetails để trả về theo chuẩn RFC 7807.
                // Bạn có thể thay bằng ErrorResponse nếu muốn đồng bộ format với controller.
                var problem = new ProblemDetails
                {
                    Title = "Lỗi hệ thống",
                    Status = StatusCodes.Status500InternalServerError
                };

                // Thêm extension để chứa mã lỗi nội bộ và traceId (hữu ích khi support)
                problem.Extensions["errorCode"] = ErrorCodes.SERVER_ERROR;
                problem.Extensions["traceId"] = context.TraceIdentifier;

                // Thiết lập response (JSON + status code)
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = problem.Status ?? 500;

                // Ghi ProblemDetails ra client dưới dạng JSON
                await context.Response.WriteAsJsonAsync(problem);
            }
        }
    }

    // Extension method để dễ đăng ký middleware trong Startup/Program:
    // app.UseGlobalExceptionHandling();
    public static class GlobalExceptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseGlobalExceptionHandling(this IApplicationBuilder app)
            => app.UseMiddleware<GlobalExceptionMiddleware>();
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TEST_WEB_API.Data; // thêm using cho DbContext
using TEST_WEB_API.Middleware;
using TEST_WEB_API.Models;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();

// customize automatic 400 response for [ApiController]
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = ctx =>
    {
        var errors = ctx.ModelState
            .Where(kv => kv.Value!.Errors.Count > 0)
            .ToDictionary(
                kv => kv.Key,
                kv => kv.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
            );

        var error = new ErrorResponse
        {
            ErrorCode = ErrorCodes.INVALID_DATA,
            Message = "Dữ liệu đầu vào không hợp lệ",
            Details = errors
        };

        return new BadRequestObjectResult(error);
    };
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<MyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
//ngữ cảnh cơ sở dữ liệu là my DbContext, sử dụng SQL Server với chuỗi kết nối từ cấu hình
var app = builder.Build();
// Đăng ký Middleware xử lý lỗi toàn cục đầu tiên
//app.UseMiddleware<GlobalExceptionMiddleware>();

//
app.UseExceptionHandler("/error");

// Bật Swagger luôn để demo
app.UseSwagger();
app.UseSwaggerUI();

//Xử lí tại chỗ Global exception handler (UseExceptionHandler) — sẽ catch các exception chưa bắt và trả ProblemDetails/extension
    //app.UseExceptionHandler(errorApp =>
    //{
    //    errorApp.Run(async context =>
    //    {
    //        var feature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();
    //var ex = feature?.Error;

    //var problem = new ProblemDetails
    //{
    //    Title = "Lỗi hệ thống",
    //    Detail = app.Environment.IsDevelopment() ? ex?.Message : null,
    //    Status = StatusCodes.Status500InternalServerError
    //};
    //problem.Extensions["errorCode"] = ErrorCodes.SERVER_ERROR;
    //problem.Extensions["traceId"] = context.TraceIdentifier;

    //context.Response.ContentType = "application/json";
    //context.Response.StatusCode = problem.Status ?? 500;
    //await context.Response.WriteAsJsonAsync(problem);
    //    });
    //});

// Chuẩn hóa 404 route-miss thành ErrorResponse
app.UseStatusCodePages(async ctx =>
{
    var response = ctx.HttpContext.Response;
    if (response.ContentType == null)
        response.ContentType = "application/json";

    if (response.StatusCode == StatusCodes.Status404NotFound)
    {
        var err = new ErrorResponse
        {
            ErrorCode = ErrorCodes.NOT_FOUND,
            Message = "Không tìm thấy endpoint (route) được gọi",
            Details = null
        };
        await response.WriteAsJsonAsync(err);
    }
});
// Các Middleware khác (Auth, Routing...)

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program { }

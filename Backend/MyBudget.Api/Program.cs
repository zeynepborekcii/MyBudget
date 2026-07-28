using MyBudget.Application;
using MyBudget.Infrastructure;
using MyBudget.Api.Extensions;
using MyBudget.Api.Middlewares;
using Serilog;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

// Serilog Host seviyesinde yapılandırılıyor
builder.Host.UseSerilog((context, loggerConfiguration) => 
    loggerConfiguration.ReadFrom.Configuration(context.Configuration));

// Her katmanın kendi bağımlılıkları temiz bir şekilde ekleniyor
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddApiServices(builder.Configuration);

// API seviyesinde standart dışı hatalar için ProblemDetails servisi (RFC7807)
builder.Services.AddProblemDetails();

var app = builder.Build();

// Linux/Docker (Nginx, Traefik vs) arkasında barındırılacak uygulamalar için Forwarded Headers
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

// Geliştirme ortamı yapılandırmaları
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    // Canlı (Production) ortamda güvenlik için zorunlu HTTPS (Strict Transport Security)
    app.UseHsts();
}

// Global Exception Middleware eklentisi
app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

// Health check endpoint'i map ediliyor
app.MapHealthChecks("/health");

app.MapControllers();

app.Run();

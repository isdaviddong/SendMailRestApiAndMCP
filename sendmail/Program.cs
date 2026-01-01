using Azure;
using Azure.Communication.Email;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using ModelContextProtocol.AspNetCore;
using sendmail.Services;
using sendmail.Tools;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 設定日誌輸出到標準錯誤
builder.Logging.AddConsole(consoleLogOptions =>
{
    consoleLogOptions.LogToStandardErrorThreshold = LogLevel.Trace;
});

// 從設定檔讀取 ACS 連線字串
var acsConnectionString = builder.Configuration["ACS:ConnectionString"];
var defaultSenderAddress = builder.Configuration["ACS:SenderAddress"];

// 建立 EmailService 實例
var emailService = new EmailService(acsConnectionString, defaultSenderAddress);

// 註冊 EmailService 為 Singleton（供 MCP Tool 使用）
builder.Services.AddSingleton(emailService);

// 註冊 MCP Server + HTTP(SSE) transport + 自動掃描 tools
builder.Services
    .AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

// 掛上 MCP middleware（提供 /sse + 對應的 POST message endpoint）
app.MapMcp();

// 郵件發送 API
app.MapPost("/api/sendmail", async (EmailRequest request) =>
{
    try
    {
        var result = await emailService.SendMailAsync(
            recipientAddress: request.RecipientAddress,
            subject: request.Subject,
            plainText: request.PlainText,
            html: request.Html,
            senderAddress: request.SenderAddress
        );
        
        return Results.Ok(new 
        { 
            success = true, 
            status = result.Status.ToString(), 
            operationId = result.OperationId 
        });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new 
        { 
            success = false, 
            error = ex.Message 
        });
    }
})
.WithName("SendEmail");

app.Run();

record EmailRequest(
    string RecipientAddress,
    string Subject,
    string? PlainText = null,
    string? Html = null,
    string? SenderAddress = null
);

// 讓測試專案可以存取 Program 類別
public partial class Program { }

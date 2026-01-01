using System.ComponentModel;
using ModelContextProtocol.Server;
using sendmail.Services;

namespace sendmail.Tools;

[McpServerToolType]
public class SendMailTool
{
    private readonly EmailService _emailService;

    public SendMailTool(EmailService emailService)
    {
        _emailService = emailService;
    }

    [McpServerTool, Description("發送電子郵件")]
    public async Task<string> SendEmail(
        [Description("收件者電子郵件地址")] string recipientAddress,
        [Description("郵件主旨")] string subject,
        [Description("純文字內容（可選）")] string? plainText = null,
        [Description("HTML 內容（可選）")] string? html = null,
        [Description("寄件者電子郵件地址（可選，未提供則使用預設值）")] string? senderAddress = null)
    {
        try
        {
            var result = await _emailService.SendMailAsync(
                recipientAddress: recipientAddress,
                subject: subject,
                plainText: plainText,
                html: html,
                senderAddress: senderAddress
            );

            return $"郵件發送成功！狀態: {result.Status}, 操作 ID: {result.OperationId}";
        }
        catch (Exception ex)
        {
            return $"郵件發送失敗: {ex.Message}";
        }
    }
}

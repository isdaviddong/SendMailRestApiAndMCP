using Azure;
using Azure.Communication.Email;

namespace sendmail.Services;

public class EmailService
{
    private readonly string _connectionString;
    private readonly string _defaultSenderAddress;

    public EmailService(string connectionString, string defaultSenderAddress)
    {
        _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        _defaultSenderAddress = defaultSenderAddress ?? throw new ArgumentNullException(nameof(defaultSenderAddress));
    }

    public async Task<EmailSendResult> SendMailAsync(
        string recipientAddress,
        string subject,
        string? plainText = null,
        string? html = null,
        string? senderAddress = null)
    {
        if (string.IsNullOrWhiteSpace(recipientAddress))
            throw new ArgumentException("收件者地址不能為空", nameof(recipientAddress));
        
        if (string.IsNullOrWhiteSpace(subject))
            throw new ArgumentException("主旨不能為空", nameof(subject));

        var emailClient = new EmailClient(_connectionString);

        var content = new EmailContent(subject)
        {
            PlainText = plainText,
            Html = html
        };

        var message = new EmailMessage(
            senderAddress: senderAddress ?? _defaultSenderAddress,
            recipientAddress: recipientAddress,
            content: content
        );

        // 等待送出完成
        EmailSendOperation op = await emailClient.SendAsync(WaitUntil.Completed, message);
        
        return new EmailSendResult(op.Value.Status, op.Id);
    }
}

public record EmailSendResult(EmailSendStatus Status, string OperationId);

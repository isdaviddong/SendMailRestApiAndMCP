# SendMail Services

一個基於 Azure Communication Services (ACS) 的電子郵件發送服務，提供 REST API 和 MCP (Model Context Protocol) 介面，支援透過程式化方式發送電子郵件。

## 目錄

- [專案說明](#專案說明)
- [Azure Communication Services 介紹](#azure-communication-services-介紹)
- [資料夾結構](#資料夾結構)
- [檔案說明](#檔案說明)
- [核心程式碼說明](#核心程式碼說明)
- [使用方式](#使用方式)
- [使用注意事項](#使用注意事項)

---

## 專案說明

本專案使用 **ASP.NET Core 9.0** 建立了一個電子郵件發送服務，整合 Azure Communication Services 的 Email 功能。專案提供兩種使用介面：

1. **REST API**：透過 HTTP POST 端點發送電子郵件
2. **MCP Server**：支援 Model Context Protocol，可與 AI 助手（如 GitHub Copilot、Claude Desktop）整合

### 主要功能

- ✉️ 支援純文字和 HTML 格式郵件
- 🔧 提供 REST API 和 MCP 兩種介面
- 📝 完整的單元測試和整合測試
- 🚀 使用 Azure Communication Services 雲端服務
- 🔒 支援自訂寄件者地址（需 Azure ACS 設定）

---

## Azure Communication Services 介紹

### 什麼是 Azure Communication Services (ACS)？

**Azure Communication Services (ACS)** 是 Microsoft Azure 提供的雲端通訊平台，讓開發者能夠輕鬆地在應用程式中加入通訊功能，包括：

- **Email**：發送交易性電子郵件（如帳號驗證、訂單確認、通知信件）
- **SMS**：發送簡訊通知
- **Voice & Video**：語音和視訊通話
- **Chat**：即時聊天功能

### Email 服務特色

1. **高可靠性**：Azure 基礎設施保證高可用性
2. **易於整合**：透過 SDK 快速整合到應用程式
3. **可擴展性**：支援大量郵件發送
4. **監控與分析**：提供發送狀態追蹤和分析
5. **合規性**：符合 GDPR、HIPAA 等規範

### 使用場景

- 交易性郵件：訂單確認、帳號驗證、密碼重設
- 通知郵件：系統通知、狀態更新
- 警報郵件：安全警報、系統監控通知

### 費用

- **免費額度**：每月前 250 封免費
- **付費方案**：超過免費額度後，每 1,000 封約 $0.30 USD
- [詳細價格資訊](https://azure.microsoft.com/zh-tw/pricing/details/communication-services/)

### 設定步驟

1. 在 Azure Portal 建立 Communication Services 資源
2. 啟用 Email 服務並設定網域（可使用 Azure 提供的免費網域）
3. 取得 Connection String 和 Sender Address
4. 將設定加入 `appsettings.json`

---

## 資料夾結構

```
sendmailservices/
├── sendmail/                      # 主要專案
│   ├── Services/                  # 服務層
│   │   └── EmailService.cs        # 電子郵件發送服務
│   ├── Tools/                     # MCP 工具
│   │   └── SendMailTool.cs        # MCP 郵件發送工具
│   ├── Properties/
│   │   └── launchSettings.json    # 啟動設定
│   ├── appsettings.json           # 應用程式設定（含 ACS 連線資訊）
│   ├── Program.cs                 # 應用程式進入點
│   └── sendmail.csproj            # 專案檔
├── sendmailTests/                 # 測試專案
│   ├── Services/
│   │   └── EmailServiceTests.cs   # EmailService 單元測試
│   └── sendmailTests.csproj       # 測試專案檔
├── .vscode/                       # VS Code 設定
│   └── mcp.json                   # MCP 伺服器設定
└── sendmail.sln                   # 解決方案檔
```

---

## 檔案說明

### 核心檔案

#### `Program.cs`
應用程式的進入點，負責：
- 設定 ASP.NET Core 服務
- 註冊 MCP Server 和 HTTP Transport
- 建立 EmailService 實例
- 定義 REST API 端點
- 啟動 Web 應用程式

#### `Services/EmailService.cs`
封裝 Azure Communication Services Email 功能的服務類別：
- 管理 ACS 連線
- 提供 `SendMailAsync` 方法發送郵件
- 支援純文字和 HTML 格式
- 驗證輸入參數

#### `Tools/SendMailTool.cs`
MCP (Model Context Protocol) 工具類別：
- 使用 `[McpServerTool]` 屬性標註
- 提供 AI 助手可呼叫的 `SendEmail` 方法
- 透過 EmailService 發送郵件
- 回傳友善的執行結果訊息

#### `appsettings.json`
應用程式設定檔：
```json
{
  "ACS": {
    "ConnectionString": "您的 ACS 連線字串",
    "SenderAddress": "您的寄件者地址"
  }
}
```

### 測試檔案

#### `sendmailTests/Services/EmailServiceTests.cs`
包含兩個測試方法：
1. `SendMailAsyncTest`：測試直接呼叫 EmailService
2. `SendMailViaWebApiTest`：測試透過 REST API 發送郵件（需手動啟動服務）

---

## 核心程式碼說明

### 1. EmailService 核心邏輯

```csharp
public async Task<EmailSendResult> SendMailAsync(
    string recipientAddress,
    string subject,
    string? plainText = null,
    string? html = null,
    string? senderAddress = null)
{
    // 1. 驗證必要參數
    if (string.IsNullOrWhiteSpace(recipientAddress))
        throw new ArgumentException("收件者地址不能為空", nameof(recipientAddress));
    
    if (string.IsNullOrWhiteSpace(subject))
        throw new ArgumentException("主旨不能為空", nameof(subject));

    // 2. 建立 ACS Email Client
    var emailClient = new EmailClient(_connectionString);

    // 3. 建立郵件內容
    var content = new EmailContent(subject)
    {
        PlainText = plainText,
        Html = html
    };

    // 4. 建立郵件訊息
    var message = new EmailMessage(
        senderAddress: senderAddress ?? _defaultSenderAddress,
        recipientAddress: recipientAddress,
        content: content
    );

    // 5. 發送並等待完成
    EmailSendOperation op = await emailClient.SendAsync(WaitUntil.Completed, message);
    
    // 6. 回傳結果
    return new EmailSendResult(op.Value.Status, op.Id);
}
```

### 2. MCP Tool 整合

```csharp
[McpServerToolType]
public class SendMailTool
{
    private readonly EmailService _emailService;

    // 透過建構函式注入 EmailService
    public SendMailTool(EmailService emailService)
    {
        _emailService = emailService;
    }

    // 使用 McpServerTool 屬性標註，讓 AI 助手可以呼叫
    [McpServerTool, Description("發送電子郵件")]
    public async Task<string> SendEmail(
        [Description("收件者電子郵件地址")] string recipientAddress,
        [Description("郵件主旨")] string subject,
        [Description("純文字內容（可選）")] string? plainText = null,
        [Description("HTML 內容（可選）")] string? html = null,
        [Description("寄件者電子郵件地址（可選）")] string? senderAddress = null)
    {
        var result = await _emailService.SendMailAsync(...);
        return $"郵件發送成功！狀態: {result.Status}, 操作 ID: {result.OperationId}";
    }
}
```

### 3. MCP Server 設定

在 `Program.cs` 中註冊 MCP Server：

```csharp
// 註冊 MCP Server + HTTP(SSE) transport + 自動掃描 tools
builder.Services
    .AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();

// 掛上 MCP middleware（提供 /sse 端點）
app.MapMcp();
```

### 4. REST API 端點

```csharp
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
        return Results.BadRequest(new { success = false, error = ex.Message });
    }
})
.WithName("SendEmail");
```

---

## 使用方式

### 方式一：REST API

1. **啟動服務**
   ```bash
   cd sendmail
   dotnet run
   ```

2. **發送 POST 請求**
   ```bash
   curl -X POST http://localhost:57972/api/sendmail \
     -H "Content-Type: application/json" \
     -d '{
       "recipientAddress": "user@example.com",
       "subject": "測試郵件",
       "plainText": "這是純文字內容",
       "html": "<h1>這是 HTML 內容</h1>"
     }'
   ```

3. **回應範例**
   ```json
   {
     "success": true,
     "status": "Succeeded",
     "operationId": "d31d400b-24e8-4d5a-a19e-c4061df1b8a6"
   }
   ```

### 方式二：MCP (搭配 AI 助手)

1. **設定 MCP 伺服器**（`.vscode/mcp.json`）
   ```json
   {
     "mcpServers": {
       "myleavemcp": {
         "type": "stdio",
         "command": "dotnet",
         "args": ["run", "--project", "d:/sendmailservices/sendmail/sendmail.csproj"],
         "env": {}
       }
     }
   }
   ```

2. **在 AI 助手中使用**
   - 直接對 GitHub Copilot 或 Claude 說：
   ```
   我要發信給 user@example.com，標題是「測試郵件」，內容是「Hello World」
   ```

3. **AI 會自動呼叫 SendEmail 工具**

### 方式三：直接使用 EmailService

```csharp
var emailService = new EmailService(connectionString, senderAddress);
var result = await emailService.SendMailAsync(
    recipientAddress: "user@example.com",
    subject: "測試郵件",
    plainText: "這是純文字內容"
);
Console.WriteLine($"狀態: {result.Status}, 操作 ID: {result.OperationId}");
```

---

## 使用注意事項

### ⚠️ 安全性

1. **不要將敏感資訊提交到版本控制**
   - `appsettings.json` 中的 `ConnectionString` 包含 Access Key
   - 建議使用環境變數或 Azure Key Vault
   - 將 `appsettings.json` 加入 `.gitignore`

2. **使用 User Secrets（開發環境）**
   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "ACS:ConnectionString" "您的連線字串"
   dotnet user-secrets set "ACS:SenderAddress" "您的寄件者地址"
   ```

3. **使用環境變數（生產環境）**
   ```bash
   export ACS__ConnectionString="您的連線字串"
   export ACS__SenderAddress="您的寄件者地址"
   ```

### 📧 Email 發送限制

1. **免費額度**：每月 250 封免費
2. **寄件者網域**：
   - 使用 Azure 提供的免費網域：`*.azurecomm.net`
   - 或設定自訂網域（需驗證 DNS）
3. **收件者限制**：單次最多 50 個收件者
4. **附件大小**：建議小於 10MB

### 🧪 測試建議

1. **使用測試用收件者地址**
   - 避免使用真實用戶的 Email 進行測試
   
2. **檢查 Azure Portal 中的發送狀態**
   - 在 Communication Services 資源中可查看發送記錄

3. **執行測試前啟動服務**
   - `SendMailViaWebApiTest` 需要先執行 `dotnet run`

### 🔧 疑難排解

1. **郵件發送失敗**
   - 檢查 Connection String 是否正確
   - 確認 Sender Address 與 Azure ACS 設定一致
   - 查看 Azure Portal 中的錯誤訊息

2. **MCP 工具無法使用**
   - 確認專案已正確啟動
   - 檢查 `.vscode/mcp.json` 設定是否正確
   - 重新啟動 VS Code

3. **API 回傳 400 錯誤**
   - 檢查請求的 JSON 格式
   - 確認必要欄位（recipientAddress、subject）已提供

### 📦 部署注意事項

1. **使用 HTTPS**
   - 生產環境務必啟用 HTTPS
   - 取消註解 `app.UseHttpsRedirection();`

2. **設定 CORS**（如需前端呼叫）
   ```csharp
   builder.Services.AddCors(options =>
   {
       options.AddPolicy("AllowAll", builder =>
           builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
   });
   app.UseCors("AllowAll");
   ```

3. **監控與日誌**
   - 建議整合 Application Insights
   - 記錄發送成功/失敗的數量和原因

### 📚 相關資源

- [Azure Communication Services 文件](https://docs.microsoft.com/azure/communication-services/)
- [Model Context Protocol 規範](https://modelcontextprotocol.io/)
- [ASP.NET Core 文件](https://docs.microsoft.com/aspnet/core/)

---

## 授權

MIT, 本專案僅供學習和開發參考使用。

## 聯絡方式

如有問題或建議，請建立 Issue 或 Pull Request。

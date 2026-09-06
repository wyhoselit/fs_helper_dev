# Other — Foreshow.Helper-Foreshow.Helper.Communication

## Foreshow.Helper.Communication – Overview  
Provides utility classes for external communications: SMS via Every8d SOAP service, email via `MailSender`, XMPP via `XmppAccesser`, and file‑share access via `NetworkShareAccesser`. Centralizes configuration, logging (log4net), and extension methods.

## Configuration  
- `App.config` → `<applicationSettings>` stores endpoint URL `Foreshow_Helper_Communication_Every8dService_SMS`.  
- `log4net` configured in `Foreshow.Helper.Communication.Debug.config`. Console + rolling file appender.  
- Settings class (`Properties/Settings.Designer.cs`) exposes `Settings.Default.Foreshow_Helper_Communication_Every8dService_SMS`.

## Key Namespaces & Types  

| Namespace | Primary Types | Role |
|-----------|----------------|------|
| `Foreshow.Helper.Communication.Every8d` | `Every8DAccesser`, `Every8DAsyncExtensions`, `E8DSentDetail`, `XmlExtensions` | Wrap SOAP calls to Every8d SMS service. |
| `Foreshow.Helper.Communication.Mail` | `IMailSender`, `IMailSenderSettings`, `MailSender`, `MailSenderAsyncExtensions`, `MailSenderSettings`, `IHideObjectMembers` | Fluent email API, hides `object` members for IntelliSense. |
| `Foreshow.Helper.Communication.Xmpp` | `XmppAccesser`, `XmppExtension`, `XmppSetting`, `IXmppSetting` | XMPP client based on Sharp.Xmpp. |
| `Foreshow.Helper.Communication.NetworkShare` | `NetworkShareAccesser`, `NetworkShareExtensions` | LAN file‑share helpers. |
| `Foreshow.Helper.Communication.Properties` | `Settings` | Strong‑typed app settings. |

## Every8d SMS flow  

```csharp
var accessor = new Every8DAccesser();
string session = accessor.GetConnection(userId, password);
string result  = accessor.SendSms(session, subject, content, mobile, sendTime);
accessor.CloseConnection(session);
```

- `Every8DAccesser` creates `SMS` proxy (auto‑generated SOAP client).  
- `SMS` ctor reads endpoint from `Settings.Default.Foreshow_Helper_Communication_Every8dService_SMS`.  
- Calls (`getConnection`, `sendSMS`, `closeConnection`, etc.) map one‑to‑one to SOAP operations defined in `SMS.wsdl`.  
- Async variants (`SendSmsAsync`, `GetConnectionAsync`, …) forward to generated `*Async` methods.

### Important internal methods  

- `SMS.IsLocalFileSystemWebService(string)` – decides default credential usage.  
- `Every8DAccesser` → `new SMS()` → `SMS.Invoke/InvokeAsync`.  

## Email flow  

```csharp
IMailSenderSettings settings = new MailSenderSettings { Host = "smtp.example.com", Port = 587, ... };
IMailSender sender = new MailSender(settings);
sender.Send(to, subject, body);   // sync
await sender.SendAsync(to, subject, body); // async via MailSenderAsyncExtensions
```

- `IHideObjectMembers` hides `Object` methods from fluent API.  
- `MailSender` implements `IMailSender`. Uses `System.Net.Mail.SmtpClient`.  
- Settings class (`MailSenderSettings`) holds SMTP credentials, from‑address, etc.

## XMPP flow  

```csharp
var xmpp = new XmppAccesser(new XmppSetting { Server = "chat.example.com", Username = "...", Password = "..." });
xmpp.Connect();
xmpp.SendMessage(toJid, "Hello");
xmpp.Disconnect();
```

- Relies on `Sharp.Xmpp` project reference.  
- `XmppExtension` adds convenience methods (e.g., `SendMessage(this XmppAccesser, ...)`).

## Network Share flow  

```csharp
var ns = new NetworkShareAccesser(@"\\server\share", domain, user, pass);
ns.WriteFile(@"folder\file.txt", data);
var bytes = ns.ReadFile(@"folder\file.txt");
```

- `NetworkShareExtensions` provide `CopyTo`, `DeleteIfExists`, etc.

## Logging  
All components use `log4net`. Logger fetched via `LogManager.GetLogger(typeof(ClassName))`. Configuration auto‑loads from `FSHelper.Log.config` (referenced in `AssemblyInfo.cs`).

## Integration points  

```mermaid
graph TD
    A[Every8DAccesser] -->|uses| B[SMS web service]
    C[MailSender] -->|uses| D[SmtpClient]
    E[XmppAccesser] -->|uses| F[Sharp.Xmpp]
    G[NetworkShareAccesser] -->|uses| H[System.IO]
    I[Foreshow.Helper] -->|references| A
    I -->|references| C
    I -->|references| E
    I -->|references| G
```

- `Foreshow.Helper` project references this assembly for all communication needs.  
- `Foreshow.Helper.Model` provides data contracts (e.g., `E8DSentDetail`).  

## Extending / Maintaining  

- Add new SOAP operation: regenerate web reference, update `Every8DAccesser` wrapper.  
- Add email feature: implement `IMailSender` or extend `MailSender`.  
- Change endpoint: edit value in `App.config` or update `Settings.settings`.  
- Logging level: modify `Foreshow.Helper.Communication.Debug.config` root `<level value="..."/>`.  

## Build notes  

- Targets .NET Framework 4.5.2.  
- NuGet restores `log4net 2.0.8`.  
- Post‑build copies binaries to `..\Release.Packages\FsLibs.Communication` and cleans PDB/XML.  

---  
**Security**: SOAP endpoint reachable over HTTP. Consider switching to HTTPS; update URL in settings.  
**Thread safety**: `SMS` client not thread‑safe; instantiate per logical operation or protect with lock.  
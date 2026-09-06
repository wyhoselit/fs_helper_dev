# Foreshow.Helper — Foreshow.Helper-Foreshow.Helper.Communication

# Foreshow.Helper.Communication

.NET 4.5.2 library. SMTP mail, SMS via Every8D SOAP API, XMPP chat, Windows network share access.

---

## Architecture

```
Foreshow.Helper.Communication
├── Every8d/          SMS via Every8D.com SOAP API
├── Mail/             SMTP sender with anti-spam pooling
├── NetworkShare/     Windows UNC share access via WNetUseConnection
├── Xmpp/             XMPP chat via Sharp.Xmpp
└── Model/            MailSenderException
```

Dependencies:
- `Foreshow.Helper.Model` — `OperationStatus`
- `Sharp.Xmpp` — XMPP client
- `log4net` — logging
- `Mpr.dll` — Windows network API (P/Invoke)

---

## Every8d — SMS via SOAP API

`Every8DAccesser` wraps the `http://api.every8d.com/API21/SOAP/SMS.asmx` SOAP service.

### Lifecycle

```
1. Access(userId, password) → Every8DAccesser
2. GetConnection() → SessionKey (valid same day only)
3. SendSms() / GetCredit()
4. CloseConnection()
5. Dispose()  (or use using block)
```

SessionKey expires at midnight. Call `GetConnection()` before each send if reconnecting next day.

### Key Methods

| Method | Returns | Notes |
|--------|---------|-------|
| `Access(userId, password)` | `Every8DAccesser` | Factory, does not connect |
| `GetConnection()` | `OperationStatus` | Throws if fails |
| `SendSms(subject, content, mobile, sendTime)` | `OperationStatus` | `sendTime` format: `yyyyMMddHHmmss`, empty = immediate |
| `GetCredit()` | `double` | Remaining SMS credits |
| `CloseConnection()` | `OperationStatus` | Call after send complete |
| `Dispose()` | — | Calls `CloseConnection()` |

### E8DSentDetail

Parsed from Every8D response: `CREDIT,SENDED,COST,UNSEND,BATCH_ID`

```csharp
var result = accesser.SendSms(subject, content, "+886912345678");
var detail = (E8DSentDetail)result.Data;
// detail.Credit, detail.Sended, detail.Cost, detail.Unsend, detail.BatchId
```

### Async

```csharp
accesser.SendSmsAsync(subject, content, mobile);
// Wraps sync call in Task.Run — does NOT use APM pattern
```

---

## Mail — SMTP with Anti-Spam Pool

`MailSender` / `IMailSender` sends emails via `System.Net.Mail.SmtpClient`.

### Configuration

Config file must contain section named by constructor argument (default `"MailSenderSettings"`):

```xml
<configuration>
  <configSections>...</configSections>
  <MailSenderSettings>
    <add key="SmtpServer" value="smtp.example.com"/>
    <add key="SmtpServerPort" value="25"/>
    <add key="SmtpUserName" value="user"/>
    <add key="SmtpPassword" value="pass"/>
    <add key="EnableSsl" value="false"/>
    <add key="AntiSpamMessagesPoolOn" value="true"/>
    <add key="AntiSpamPoolMessageLifeTime" value="5"/>
  </MailSenderSettings>
</configuration>
```

### Usage

```csharp
// Default singleton
MailSender.Default.Send(from, to, subject, body);

// Custom settings
var settings = new MailSenderSettings("smtp.example.com", 587, "user", "pass", enableSsl: true);
var sender = new MailSender(settings);
sender.Send(from, to, subject, body, attachments: new[] { attachment });

// Static default
MailSender.Default = new MailSender("MySettings");
```

### Send Overloads

`Send()` accepts combinations of:
- `string from/to` or `IList<string> addresses` (multiple recipients)
- `IList<string> ccAddresses` (carbon copy)
- `Attachment[]` or `IList<string>` (file paths → auto-converted)
- `bodyForAntiSpam` (pooling key, see below)

`SendSeparately()` — sends one email per recipient (Bcc behavior without Bcc header).

### Anti-Spam Pool

When `AntiSpamMessagesPoolOn=true`, duplicate messages within `AntiSpamPoolMessageLifeTime` minutes are suppressed. The `bodyForAntiSpam` parameter overrides the body as the pool key.

```csharp
sender.Send(from, to, subject, "Hello World", bodyForAntiSpam: "greeting-001");
// Second call with same bodyForAntiSpam within 5 min → dropped
```

SmtpClient instance is lazily created and cached per `MailSender`.

### Async

```csharp
await sender.SendAsync(from, to, subject, body);
```

---

## NetworkShare — Windows UNC Access

`NetworkShareAccesser` maps a Windows network share for the current process using `WNetUseConnection`.

### Usage

```csharp
using (NetworkShareAccesser.Access(@"\\SERVER", "DOMAIN", "user", "password"))
{
    File.Copy(@"C:\local.txt", @"\\SERVER\share\remote.txt");
}
// Connection dropped on Dispose
```

### Factory Methods

| Method | Credentials |
|--------|-------------|
| `Access(remoteComputerName)` | Interactive prompt |
| `Access(remoteComputerName, domainOrComputerName, username, password)` | Full explicit |
| `Access(remoteComputerName, "user", "password")` | Username only (no domain) |

### UNC Path Helper

```csharp
"D:".ToUncPath("SERVER");      // \\SERVER\D
"Data\Files".ToUncPath("SERVER"); // \\SERVER\Data\Files
```

### Warning

Dispose is critical. Undisposed connections persist in Windows. Check with `net use` in cmd.

---

## Xmpp — Instant Messaging

`XmppAccesser` wraps `Sharp.Xmpp` for XMPP/Jabber messaging.

### Configuration

```csharp
public class XmppSetting : IXmppSetting
{
    public string Server { get; set; }      // XMPP server hostname
    public int Port { get; set; }           // Default 5222
    public string Username { get; set; }    // JID local part
    public string Password { get; set; }
    public string Resource { get; set; }    // JID resource (optional)
}
```

### Usage

```csharp
var setting = new XmppSetting { Server = "jabber.org", Username = "me", Password = "pass" };
using (var xmpp = new XmppAccesser(setting))
{
    var result = xmpp.Connect();
    if (!result.Status) throw new Exception(result.Message);

    xmpp.SendMessage("other@jabber.org", "Hello");
    var roster = xmpp.GetJid();  // Contact list
}
```

### Key Methods

| Method | Returns | Notes |
|--------|---------|-------|
| `Connect()` | `OperationStatus` | Establishes connection |
| `SendMessage(toJid, body)` | `OperationStatus` | Sends chat message |
| `GetJid()` | `IEnumerable<Contact>` | Roster/contact list |
| `Dispose()` | — | Closes XMPP session |

### Contact

```csharp
public class Contact
{
    public Jid Jid { get; }
    public string DisplayName { get; }
    public string Status { get; }
    public bool Online { get; }
}
```

---

## Error Handling

All operations return `OperationStatus`:

```csharp
public class OperationStatus
{
    public bool Status { get; set; }
    public string Message { get; set; }
    public object Data { get; set; }  // E8DSentDetail, etc.
}
```

`Every8DAccesser` throws on connection failure; returns `OperationStatus` on send.

`NetworkShareAccesser` throws `Win32Exception` on WNet failure.

`MailSender` throws `MailSenderException` on missing config section.

---

## Log Output

`log4net` configured via `FSHelper.Log.config`. Each sub-namespace logs:
- `DEBUG` — method entry, parameters (sensitive data masked)
- `INFO` — send targets, attachment counts
- `ERROR` — exceptions, failed operations

---
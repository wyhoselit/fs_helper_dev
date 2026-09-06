# Communication Services

# Communication Services Module

The Communication Services module provides unified abstractions for sending messages across multiple channels: SMS (via Every8D), email (SMTP), XMPP instant messaging, and network file share access. It wraps third-party services and protocols behind consistent interfaces, handling authentication, connection lifecycle, and error handling.

## Architecture Overview

```mermaid
graph TB
    subgraph "Communication Services"
        MailSender["MailSender<br/>SMTP email"]
        Every8DAccesser["Every8DAccesser<br/>SMS gateway"]
        XmppAccesser["XmppAccesser<br/>Instant messaging"]
        NetworkShareAccesser["NetworkShareAccesser<br/>UNC file access"]
    end
    
    subgraph "Configuration"
        IMailSenderSettings
        IXmppSetting
    end
    
    subgraph "External Dependencies"
        SmtpClient["System.Net.Mail<br/>SmtpClient"]
        Every8DService["Every8D SMS<br/>Web Service"]
        XmppClient["Sharp.Xmpp<br/>XmppClient"]
        Win32["Windows Mpr.dll<br/>WNetUseConnection"]
    end
    
    MailSender --> IMailSenderSettings
    MailSender --> SmtpClient
    Every8DAccesser --> Every8DService
    XmppAccesser --> IXmppSetting
    XmppAccesser --> XmppClient
    NetworkShareAccesser --> Win32
```

## Module Structure

The module is organized into four sub-namespaces under `Foreshow.Helper.Communication`:

| Namespace | Purpose | Entry Point |
|-----------|---------|-------------|
| `Every8d` | SMS messaging via Every8D gateway | `Every8DAccesser` |
| `Mail` | SMTP email delivery | `MailSender` |
| `Xmpp` | XMPP instant messaging | `XmppAccesser` |
| `NetworkShare` | Authenticated network share access | `NetworkShareAccesser` |

Each accessor implements `IDisposable` for proper resource cleanup.

---

## SMS Messaging (Every8D)

### Every8DAccesser

The primary class for sending SMS messages through the Every8D service. It manages session-based authentication and provides both synchronous and asynchronous send operations.

**Connection Lifecycle:**

```csharp
// Factory method creates instance and establishes connection
using (var accesser = Every8DAccesser.Access(userId, password))
{
    var result = accesser.SendSms("Subject", "Message content", "0912345678");
    if (result.Status)
    {
        var detail = result.Data as E8DSentDetail;
        Console.WriteLine($"Sent {detail.Sended} messages, cost {detail.Cost}");
    }
}
```

**Key Methods:**

| Method | Purpose |
|--------|---------|
| `Access(userId, password)` | Factory method. Creates instance and calls `GetConnection()` automatically. |
| `GetConnection()` | Authenticates with Every8D, obtains a session key valid for one day. |
| `SendSms(subject, content, mobile, sendTime?)` | Sends SMS. Returns `OperationStatus` with `E8DSentDetail` in `Data` on success. |
| `GetCredit()` | Queries remaining credit balance. |
| `CloseConnection()` | Invalidates the session key. Called automatically on `Dispose()`. |

**Session Management:**

The service uses a session key pattern. Call `GetConnection()` before sending, or use the `Access()` factory which handles this. Session keys expire daily, so long-running applications should reconnect periodically.

**SendSms Parameters:**

- `subject`: Internal reference only, not sent with message
- `content`: Message body
- `mobile`: Phone number(s), comma-separated for multiple recipients. Format: `0912345678` or `+886912345678`
- `sendTime`: Optional scheduled time in `yyyyMMddHHmmss` format. Empty string for immediate send.

**Error Handling:**

Methods return `OperationStatus` objects. Check `Status` for success/failure, `Message` for error details. Negative credit values indicate system errors.

### E8DSentDetail

Parses the Every8D response string format: `CREDIT,SENDED,COST,UNSEND,BATCH_ID`

```csharp
public class E8DSentDetail
{
    public double Credit { get; set; }     // Remaining balance after send
    public double Sended { get; set; }     // Number of messages sent
    public double Cost { get; set; }       // Points deducted
    public double Unsend { get; set; }     // Messages not sent (insufficient credit)
    public string BatchId { get; set; }    // Unique batch identifier for tracking
}
```

### Every8DAsyncExtensions

Extension method for async SMS sending:

```csharp
await accesser.SendSmsAsync("Subject", "Message", "0912345678");
```

Note: This wraps the synchronous `SendSms` in `Task.Run()`. For high-throughput scenarios, consider implementing proper async I/O.

---

## Email (SMTP)

### IMailSender Interface

Defines the contract for email sending with multiple overloads for different use cases:

```csharp
public interface IMailSender
{
    IMailSenderSettings Settings { get; }
    SmtpClient SmtpClient { get; }
    
    // Core send methods
    void Send(MailMessage mailMessage, string bodyForAntiSpam = null);
    void Send(string from, string to, string subject, string body, ...);
    void Send(string fromMailAddress, IList<string> addresses, ...);  // Multiple recipients
    void Send(string fromMailAddress, IList<string> addresses, IList<string> ccAddresses, ...);
    
    // Sends separate email to each recipient
    void SendSeparately(string fromMailAddress, IList<string> addresses, ...);
}
```

### MailSender Implementation

Thread-safe implementation with anti-spam protection and connection pooling.

**Construction:**

```csharp
// From config file section
var sender = new MailSender("MailSenderSettings");

// From settings object
var settings = new MailSenderSettings(smtpServer, port, username, password, enableSsl);
var sender = new MailSender(settings);

// Static default instance
var sender = MailSender.Default;
```

**Anti-Spam Pool:**

When enabled, the sender tracks recent message bodies to prevent duplicate sends within a configurable time window. This protects against accidental spam loops.

```csharp
// Configured in settings
AntiSpamMessagesPoolOn = true;
AntiSpamPoolMessageLifeTime = 5;  // Minutes
```

**Sending Email:**

```csharp
// Simple send
sender.Send("from@example.com", "to@example.com", "Subject", "<html>Body</html>");

// With attachments
var attachments = new List<string> { @"C:\file1.pdf", @"C:\file2.xlsx" };
sender.Send("from@example.com", "to@example.com", "Subject", "Body", attachments);

// Multiple recipients (single email)
sender.Send("from@example.com", 
    new List<string> { "to1@example.com", "to2@example.com" },
    "Subject", "Body");

// Separate email per recipient
sender.SendSeparately("from@example.com", 
    new List<string> { "to1@example.com", "to2@example.com" },
    "Subject", "Body");
```

**Body Encoding:**

All messages are sent as UTF-8 HTML with delivery failure notifications enabled.

### IMailSenderSettings / MailSenderSettings

Configuration interface and implementation:

| Property | Type | Description |
|----------|------|-------------|
| `SmtpServer` | string | SMTP hostname |
| `SmtpServerPort` | int | Port (default: 25) |
| `SmtpUserName` | string | Authentication username |
| `SmtpPassword` | string | Authentication password |
| `EnableSsl` | bool | SSL/TLS toggle |
| `AntiSpamMessagesPoolOn` | bool | Enable duplicate prevention |
| `AntiSpamPoolMessageLifeTime` | int | Window in minutes for duplicate check |

**Configuration File Format:**

```xml
<configuration>
  <configSections>
    <section name="MailSenderSettings" 
             type="System.Configuration.NameValueCollection, ..." />
  </configSections>
  <MailSenderSettings>
    <add key="SmtpServer" value="smtp.example.com" />
    <add key="SmtpServerPort" value="587" />
    <add key="SmtpUserName" value="user@example.com" />
    <add key="SmtpPassword" value="password" />
    <add key="EnableSsl" value="true" />
    <add key="AntiSpamMessagesPoolOn" value="true" />
    <add key="AntiSpamPoolMessageLifeTime" value="5" />
  </MailSenderSettings>
</configuration>
```

### MailSenderAsyncExtensions

Async wrappers using `Task.Run()`:

```csharp
await sender.SendAsync("from@example.com", "to@example.com", "Subject", "Body");
await sender.SendSeparatelyAsync("from@example.com", addresses, "Subject", "Body");
```

### MailSenderException

Custom exception for configuration errors. Thrown when config section is missing or required settings are invalid.

---

## XMPP Instant Messaging

### XmppAccesser

Manages XMPP connections for instant messaging via the Sharp.Xmpp library.

**Construction:**

```csharp
// Minimal (uses default hostname from username domain)
var accesser = new XmppAccesser("user@jabber.org", "password");

// With explicit hostname
var accesser = new XmppAccesser("jabber.org", "user@jabber.org", "password");

// With port
var accesser = new XmppAccesser("jabber.org", 5222, "user@jabber.org", "password");

// With TLS option
var accesser = new XmppAccesser("jabber.org", 5223, "user@jabber.org", "password", tls: true);

// From settings object
var settings = new XmppSetting(hostname, username, password) { Port = 5222, Tls = true };
var accesser = new XmppAccesser(settings);
```

**Sending Messages:**

```csharp
// Single recipient
var result = accesser.SendMessage("recipient@jabber.org", "Hello!");

// Multiple recipients (comma-separated)
var result = accesser.SendMessage("user1@jabber.org,user2@jabber.org", "Hello all!");

// Custom separator
var result = accesser.SendMessage("user1@jabber.org;user2@jabber.org", "Hello!", ';');

// List of recipients
var recipients = new List<string> { "user1@jabber.org", "user2@jabber.org" };
var result = accesser.SendMessage(recipients, "Hello!");
```

**Connection Management:**

The `Connected` property returns an `OperationStatus` indicating connection state. If disconnected, it attempts reconnection automatically.

```csharp
var status = accesser.Connected;
if (status.Status)
{
    Console.WriteLine($"Connected as {status.Message}");
}
```

**Roster Access:**

```csharp
var contacts = accesser.Contacts;  // List<Contact>
foreach (var contact in contacts)
{
    Console.WriteLine($"{contact.Name} ({contact.Jid}) - {contact.SubscriptionState}");
}
```

**Recipient Resolution:**

The `GetJid()` method resolves recipients by name or JID from the roster, falling back to creating a new JID if not found:

```csharp
var contact = accesser.GetJid("john");  // Searches by name or JID
```

**Error Handling:**

Returns `OperationStatus` with exception details on failure. Handles `AuthenticationException`, `IOException`, `ObjectDisposedException`, and `XmppException` specifically with appropriate logging.

### Contact

Represents a roster entry:

```csharp
public class Contact
{
    public string Jid { get; set; }              // Jabber ID
    public string Name { get; set; }             // Display name
    public string SubscriptionState { get; set; } // Subscription status
    public IList<string> Groups { get; set; }     // Contact groups
    public Jid GetJid { get; }                   // Parsed JID object
}
```

### IXmppSetting / XmppSetting

Configuration for XMPP connections:

```csharp
public interface IXmppSetting
{
    string Hostname { get; }
    string SenderMail { get; }      // Username/JID
    string SenderPassword { get; }
    int Port { get; }
    bool Tls { get; }
    XmppClient XmppClient { get; }  // Pre-configured client
}
```

---

## Network Share Access

### NetworkShareAccesser

Provides authenticated access to Windows network shares (UNC paths) using Windows networking API.

**Critical: Always dispose.** Failing to call `Dispose()` leaves open connections visible via `net use` command.

**Usage Patterns:**

```csharp
// Prompt user for credentials (interactive)
using (NetworkShareAccesser.Access("REMOTE-COMPUTER"))
{
    File.Copy(@"C:\local.txt", @"\\REMOTE-COMPUTER\share\remote.txt");
}

// Programmatic credentials
using (NetworkShareAccesser.Access("REMOTE-COMPUTER", "DOMAIN\username", "password"))
{
    File.Copy(@"C:\local.txt", @"\\REMOTE-COMPUTER\share\remote.txt");
}

// Separate domain/computer name
using (NetworkShareAccesser.Access("REMOTE-COMPUTER", "DOMAIN", "username", "password"))
{
    // Access share
}
```

**Implementation Details:**

Uses P/Invoke to call Windows `Mpr.dll` functions:
- `WNetUseConnection` - Establishes connection
- `WNetCancelConnection2` - Closes connection

Connection flags:
- `CONNECT_INTERACTIVE | CONNECT_PROMPT` - For interactive authentication
- `CONNECT_UPDATE_PROFILE` - Updates user profile on disconnect

**Error Handling:**

Throws `Win32Exception` with Windows error codes on failure (access denied, bad device, invalid password, etc.).

### NetworkShareExtensions

Utility method for converting local paths to UNC paths:

```csharp
string uncPath = @"C:\Folder\File.txt".ToUncPath("REMOTE-COMPUTER");
// Result: \\REMOTE-COMPUTER\C$\Folder\File.txt
```

---

## XML Extensions

Helper methods for parsing XML responses from Every8D:

```csharp
public static class XmlExtensions
{
    public static string GetXmlInnerText(this XmlDocument doc, string xpath);
    public static int GetXmlInnerTextInt(this XmlDocument doc, string xpath);
}
```

Used internally by `Every8DAccesser` to parse connection responses.

---

## Common Patterns

### OperationStatus Return Type

Most methods return `OperationStatus` from `Foreshow.Helper.Model`:

```csharp
public class OperationStatus
{
    public bool Status { get; set; }      // Success indicator
    public string Message { get; set; }   // Status message or error
    public object Data { get; set; }      // Additional data (e.g., E8DSentDetail)
    
    public static OperationStatus CreateFromException(string message, Exception ex);
}
```

Always check `Status` before using `Data`:

```csharp
var result = accesser.SendSms(...);
if (result.Status)
{
    var detail = result.Data as E8DSentDetail;
    // Use detail
}
else
{
    Console.WriteLine($"Failed: {result.Message}");
}
```

### IDisposable Pattern

All accessors implement `IDisposable`. Always use `using` statements:

```csharp
using (var sms = Every8DAccesser.Access(userId, password))
{
    // Send messages
}
using (var xmpp = new XmppAccesser(hostname, username, password))
{
    // Send messages
}
using (var share = NetworkShareAccesser.Access(remoteComputer, user, pass))
{
    // Access files
}
```

### Extension Method Naming Convention

- `*AsyncExtensions` classes provide `Task`-based async wrappers
- Extension methods use `Task.Run()` to wrap synchronous operations
- Method names follow `MethodNameAsync` pattern

---

## Dependencies

| Library | Purpose |
|---------|---------|
| `Sharp.Xmpp` | XMPP protocol implementation |
| `log4net` | Logging throughout |
| `System.Net.Mail` | SMTP client (built-in) |
| `System.Configuration` | Config file reading |
| `System.Runtime.InteropServices` | P/Invoke for network share |
| Web Reference to Every8D | SMS gateway SOAP service |

---

## Thread Safety

- `MailSender`: Thread-safe. Uses lock on send operations and anti-spam pool access.
- `Every8DAccesser`: Not thread-safe. Use separate instances per thread.
- `XmppAccesser`: Not thread-safe. The underlying `XmppClient` is not thread-safe.
- `NetworkShareAccesser`: Not thread-safe. Connection state is instance-specific.
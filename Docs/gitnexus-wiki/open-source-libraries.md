# Open Source Libraries

# Open Source Libraries Module

## Overview

The Open Source Libraries module provides a collection of utility classes and extensions for encoding and decoding text, handling XMPP (Extensible Messaging and Presence Protocol) communication, and managing unit conversions. This module is designed to be integrated into larger applications that require these functionalities.

## Key Components

### EncodingTools

The `EncodingTools` class is a static utility class that provides methods for detecting and managing text encodings. It includes methods for detecting the encoding of a byte array, converting strings between different encodings, and reading text files with automatic encoding detection.

#### Methods

- `IsAscii(string data)`: Checks if the specified string data is ASCII data.
- `GetMostEfficientEncoding(string input)`: Gets the best encoding for usage in MIME encodings.
- `GetMostEfficientEncodingForStream(string input)`: Gets the best ISO encoding for usage in a stream.
- `GetMostEfficientEncoding(string input, int[] preferedEncodings)`: Gets the best fitting encoding from a list of possible encodings.
- `DetectOutgoingEncoding(string input)`: Detects the most probable encoding for outgoing data.
- `DetectOutgoingStreamEncoding(string input)`: Detects the most probable encoding for outgoing stream data.
- `DetectOutgoingEncodings(string input)`: Returns an array of encodings that are assumed to be appropriate for the input data.
- `DetectOutgoingStreamEncodings(string input)`: Returns an array of encodings that are assumed to be appropriate for the input stream data.
- `DetectInputCodepage(byte[] input)`: Detects the most probable codepage from a byte array.
- `DetectInputCodepages(byte[] input, int maxEncodings)`: Returns up to `maxEncodings` codepages that are assumed to be appropriate for the input data.
- `ReadTextFile(string path)`: Opens a text file and returns the content encoded in the most probable encoding.
- `OpenTextFile(string path)`: Returns a stream reader for the given text file with the best encoding applied.
- `OpenTextStream(Stream stream)`: Creates a stream reader from a stream and detects the encoding from the first bytes in the stream.

### XmppClient

The `XmppClient` class implements an XMPP client providing basic instant messaging (IM) and presence functionality as well as various XMPP extension functionality. It simplifies some of the more complicated aspects such as privacy lists and roster management.

#### Properties

- `Hostname`: The hostname of the XMPP server to connect to.
- `Port`: The port number of the XMPP service of the server.
- `Username`: The username with which to authenticate.
- `Password`: The password with which to authenticate.
- `Tls`: If true, the session will be TLS/SSL-encrypted if the server supports it.
- `Validate`: A delegate used for verifying the remote Secure Sockets Layer (SSL) certificate which is used for authentication.
- `IsEncrypted`: Determines whether the session with the server is TLS/SSL encrypted.
- `Jid`: The address of the Xmpp entity.
- `Connected`: Determines whether the instance is connected to the XMPP server.
- `Authenticated`: Determines whether the instance has been authenticated.
- `DefaultTimeOut`: The default IQ Set Time out in Milliseconds. -1 means no timeout.
- `FileTransferSettings`: Contains settings for configuring file-transfer options.
- `Im`: The underlying XmppIm instance.
- `SubscriptionRequest`: A callback method to invoke when a request for a subscription is received from another XMPP user.

#### Events

- `StatusChanged`: The event that is raised when a status notification has been received.
- `MoodChanged`: The event that is raised when a mood notification has been received.
- `ActivityChanged`: The event that is raised when an activity notification has been received.
- `AvatarChanged`: The event that is raised when a contact has updated his or her avatar.
- `Tune`: The event that is raised when a contact has published tune information.
- `Message`: The event that is raised when a chat message is received.
- `FileTransferProgress`: The event that is raised periodically for every file-transfer operation to inform subscribers of the progress of the operation.
- `FileTransferAborted`: The event that is raised when an on-going file-transfer has been aborted prematurely, either due to cancellation or error.
- `ChatStateChanged`: The event that is raised when the chat-state of an XMPP entity has changed.
- `RosterUpdated`: The event that is raised when the roster of the user has been updated, i.e., a contact has been added, removed, or updated.
- `Unsubscribed`: The event that is raised when a user or resource has unsubscribed from receiving presence notifications of the JID associated with this instance.
- `SubscriptionApproved`: The event that is raised when a subscription request made by the JID associated with this instance has been approved.
- `SubscriptionRefused`: The event that is raised when a subscription request made by the JID associated with this instance has been refused.
- `Error`: The event that is raised when an unrecoverable error condition occurs.

#### Methods

- `Connect(string resource)`: Establishes a connection to the XMPP server.
- `Authenticate(string username, string password)`: Authenticates with the XMPP server using the specified username and password.
- `SendMessage(Jid to, string body, string subject, string thread, MessageType type, CultureInfo language)`: Sends a chat message with the specified content to the specified JID.
- `SendMessage(Jid to, IDictionary<string, string> bodies, IDictionary<string, string> subjects, string thread, MessageType type, CultureInfo language)`: Sends a chat message with the specified content to the specified JID.
- `SendMessage(Message message)`: Sends the specified chat message.
- `SetStatus(Availability availability, string message, sbyte priority, CultureInfo language)`: Sets the availability status.
- `SetStatus(Availability availability, Dictionary<string, string> messages, sbyte priority)`: Sets the availability status.
- `SetStatus(Status status)`: Sets the availability status.
- `GetRoster()`: Retrieves the user's roster (contact list).
- `AddContact(Jid jid, string name, params string[] groups)`: Adds the contact with the specified JID to the user's roster.
- `RemoveContact(Jid jid)`: Removes the item with the specified JID from the user's roster.
- `RemoveContact(RosterItem item)`: Removes the specified item from the user's roster.
- `SetAvatar(string filePath)`: Publishes the image located at the specified path as the user's avatar.
- `SetvCardAvatar(string filePath)`: Publishes the image located at the specified path as the user's avatar using vcard based Avatars.
- `GetvCardAvatar(string jid, string filepath, Action callback)`: Get the vcard based Avatar of user with Jid.
- `RequestCustomIq(Jid jid, string str)`: Requests a Custom Iq from the XMPP entinty Jid.
- `SetMood(Mood mood, string description)`: Sets the user's mood to the specified mood value.
- `SetActivity(GeneralActivity activity, SpecificActivity specific, string description)`: Sets the user's activity to the specified activity value(s).
- `SetTune(string title, string artist, string track, int length, int rating, string source, string uri)`: Publishes the specified music information to contacts on the user's roster.
- `SetTune(TuneInformation tune)`: Publishes the specified music information to contacts on the user's roster.
- `InitiateFileTransfer(Jid to, string path, string description, Action<bool, FileTransfer> cb)`: Offers the specified file to the XMPP user with the specified JID and, if accepted by the user, transfers the file.
- `InitiateFileTransfer(Jid to, Stream stream, string name, long size, string description, Action<bool, FileTransfer> cb)`: Offers the XMPP user with the specified JID the file with the specified name and, if accepted by the user, transfers the file using the supplied stream.
- `CancelFileTransfer(FileTransfer transfer)`: Cancels the specified file-transfer.
- `CancelFileTransfer(string sid, Jid from, Jid to)`: Cancels the specified file-transfer.
- `Register(RegistrationCallback callback)`: Initiates in-band registration with the XMPP server in order to register a new XMPP account.
- `GetTime(Jid jid)`: Retrieves the current time of the XMPP client with the specified JID.
- `GetVersion(Jid jid)`: Retrieves the software version of the XMPP client with the specified JID.
- `GetFeatures(Jid jid)`: Returns an enumerable collection of XMPP features supported by the XMPP client with the specified JID.
- `Buzz(Jid jid, string message)`: Buzzes the user with the specified JID in order to get his or her attention.
- `Ping(Jid jid)`: Pings the user with the specified JID.
- `Block(Jid jid)`: Blocks all communication to and from the XMPP entity with the specified JID.
- `Unblock(Jid jid)`: Unblocks all communication to and from the XMPP entity with the specified JID.
- `GetBlocklist()`: Returns an enumerable collection of blocked contacts.
- `Close()`: Closes the connection with the XMPP server. This automatically disposes of the object.
- `Dispose()`: Releases all resources used by the current instance of the XmppClient class.

### Unit

The `Unit` class represents a unit of measurement. It provides methods for parsing units, converting between units, and performing arithmetic operations on units.

#### Properties

- `Name`: The name of the unit.
- `Symbol`: The symbol of the unit.
- `IsScalic`: Determines whether the unit is scalic.
- `IsDimensionless`: Determines whether the unit is dimensionless.
- `IsBaseUnit`: Determines whether the unit is a base unit.
- `IsDerivedUnit`: Determines whether the unit is a derived unit.
- `IsUnitExpr`: Determines whether the unit is a unit expression.
- `IsUnitDev`: Determines whether the unit is a unit development.
- `IsUnitBaseExpr`: Determines whether the unit is a unit base expression.
- `IsUnitConversionLibException`: Determines whether the unit is a unit conversion library exception.

#### Methods

- `Parse(string unit)`: Parses the specified unit string.
- `ParseDirect(string unit)`: Parses the specified unit string directly.
- `ArealyRegistered(string unit)`: Determines whether the specified unit is already registered.
- `GetRegisteredUnit(string unit)`: Gets the registered unit with the specified name.
- `Register(string unit)`: Registers the specified unit.
- `ToString()`: Returns a string that represents the current unit.
- `Equals(object obj)`: Determines whether the specified object is equal to the current unit.
- `IsConvertibleTo(Unit unit)`: Determines whether the current unit is convertible to the specified unit.
- `ConvertTo(Unit unit)`: Converts the current unit to the specified unit.
- `Add(Unit unit)`: Adds the specified unit to the current unit.
- `Subtract(Unit unit)`: Subtracts the specified unit from the current unit.
- `Multiply(Unit unit)`: Multiplies the current unit by the specified unit.
- `Divide(Unit unit)`: Divides the current unit by the specified unit.
- `Pow(int exponent)`: Raises the current unit to the specified exponent.
- `Sqrt()`: Returns the square root of the current unit.
- `Abs()`: Returns the absolute value of the current unit.
- `Negate()`: Returns the negation of the current unit.
- `Inverse()`: Returns the inverse of the current unit.
- `CreateNew(string unit)`: Creates a new unit with the specified name.
- `GetOrigins()`: Gets the origins of the current unit.
- `GetDuration()`: Gets the duration of the current unit.

## Architecture

The Open Source Libraries module is designed to be modular and extensible. It consists of several utility classes and extensions that can be used independently or together to provide a comprehensive set of functionalities. The module is integrated into larger applications through the use of interfaces and abstract classes, allowing for easy customization and extension.

```mermaid
classDiagram
    class EncodingTools {
        +IsAscii(string data) bool
        +GetMostEfficientEncoding(string input) Encoding
        +GetMostEfficientEncodingForStream(string input) Encoding
        +GetMostEfficientEncoding(string input, int[] preferedEncodings) Encoding
        +DetectOutgoingEncoding(string input) Encoding
        +DetectOutgoingStreamEncoding(string input) Encoding
        +DetectOutgoingEncodings(string input) Encoding[]
        +DetectOutgoingStreamEncodings(string input) Encoding[]
        +DetectInputCodepage(byte[] input) Encoding
        +DetectInputCodepages(byte[] input, int maxEncodings) Encoding[]
        +ReadTextFile(string path) string
        +OpenTextFile(string path) StreamReader
        +OpenTextStream(Stream stream) StreamReader
    }

    class XmppClient {
        +Hostname string
        +Port int
        +Username string
        +Password string
        +Tls bool
        +Validate RemoteCertificateValidationCallback
        +IsEncrypted bool
        +Jid Jid
        +Connected bool
        +Authenticated bool
        +DefaultTimeOut int
        +FileTransferSettings FileTransferSettings
        +Im XmppIm
        +SubscriptionRequest SubscriptionRequest
        +StatusChanged EventHandler<StatusEventArgs>
        +MoodChanged EventHandler<MoodChangedEventArgs>
        +ActivityChanged EventHandler<ActivityChangedEventArgs>
        +AvatarChanged EventHandler<AvatarChangedEventArgs>
        +Tune EventHandler<TuneEventArgs>
        +Message EventHandler<MessageEventArgs>
        +FileTransferProgress EventHandler<FileTransferProgressEventArgs>
        +FileTransferAborted EventHandler<FileTransferAbortedEventArgs>
        +ChatStateChanged EventHandler<ChatStateChangedEventArgs>
        +RosterUpdated EventHandler<RosterUpdatedEventArgs>
        +Unsubscribed EventHandler<UnsubscribedEventArgs>
        +SubscriptionApproved EventHandler<SubscriptionApprovedEventArgs>
        +SubscriptionRefused EventHandler<SubscriptionRefusedEventArgs>
        +Error EventHandler<Im.ErrorEventArgs>
        +Connect(string resource) void
        +Authenticate(string username, string password) void
        +SendMessage(Jid to, string body, string subject, string thread, MessageType type, CultureInfo language) void
        +SendMessage(Jid to, IDictionary<string, string> bodies, IDictionary<string, string> subjects, string thread, MessageType type, CultureInfo language) void
        +SendMessage(Message message) void
        +SetStatus(Availability availability, string message, sbyte priority, CultureInfo language) void
        +SetStatus(Availability availability, Dictionary<string, string> messages, sbyte priority) void
        +SetStatus(Status status) void
        +GetRoster() Roster
        +AddContact(Jid jid, string name, params string[] groups) void
        +RemoveContact(Jid jid) void
        +RemoveContact(RosterItem item) void
        +SetAvatar(string filePath) void
        +SetvCardAvatar(string filePath) void
        +GetvCardAvatar(string jid, string filepath, Action callback) void
        +RequestCustomIq(Jid jid, string str) void
        +SetMood(Mood mood, string description) void
        +SetActivity(GeneralActivity activity, SpecificActivity specific, string description) void
        +SetTune(string title, string artist, string track, int length, int rating, string source, string uri) void
        +SetTune(TuneInformation tune) void
        +InitiateFileTransfer(Jid to, string path, string description, Action<bool, FileTransfer> cb) void
        +InitiateFileTransfer(Jid to, Stream stream, string name, long size, string description, Action<bool, FileTransfer> cb) void
        +CancelFileTransfer(FileTransfer transfer) void
        +CancelFileTransfer(string sid, Jid from, Jid to) void
        +Register(RegistrationCallback callback) void
        +GetTime(Jid jid) DateTime
        +GetVersion(Jid jid) VersionInformation
        +GetFeatures(Jid jid) IEnumerable<Extension>
        +Buzz(Jid jid, string message) void
        +Ping(Jid jid) TimeSpan
        +Block(Jid jid) void
        +Unblock(Jid jid) void
        +GetBlocklist() IEnumerable<Jid>
        +Close() void
        +Dispose() void
    }

    class Unit {
        +Name string
        +Symbol string
        +IsScalic bool
        +IsDimensionless bool
        +IsBaseUnit bool
        +IsDerivedUnit bool
        +IsUnitExpr bool
        +IsUnitDev bool
        +IsUnitBaseExpr bool
        +IsUnitConversionLibException bool
        +Parse(string unit) Unit
        +ParseDirect(string unit) Unit
        +ArealyRegistered(string unit) bool
        +GetRegisteredUnit(string unit) Unit
        +Register(string unit) void
        +ToString() string
        +Equals(object obj) bool
        +IsConvertibleTo(Unit unit) bool
        +ConvertTo(Unit unit) Unit
        +Add(Unit unit) Unit
        +Subtract(Unit unit) Unit
        +Multiply(Unit unit) Unit
        +Divide(Unit unit) Unit
        +Pow(int exponent) Unit
        +Sqrt() Unit
        +Abs() Unit
        +Negate() Unit
        +Inverse() Unit
        +CreateNew(string unit) Unit
        +GetOrigins() IEnumerable<Unit>
        +GetDuration() TimeSpan
    }

    EncodingTools --> XmppClient : Uses
    XmppClient --> Unit : Uses
```

## Integration

The Open Source Libraries module is integrated into larger applications through the use of interfaces and abstract classes. The module provides a set of utility classes and extensions that can be used independently or together to provide a comprehensive set of functionalities. The module is designed to be modular and extensible, allowing for easy customization and extension.

## Conclusion

The Open Source Libraries module provides a collection of utility classes and extensions for encoding and decoding text, handling XMPP communication, and managing unit conversions. The module is designed to be modular and extensible, allowing for easy customization and extension. It is integrated into larger applications through the use of interfaces and abstract classes, providing a comprehensive set of functionalities.
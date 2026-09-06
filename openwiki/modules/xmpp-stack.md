---
type: Module Documentation
title: XMPP Communication Stack (Sharp.Xmpp)
description: Deep dive into the Sharp.Xmpp library, protocol extensions, and custom IQ routing. Covers XEP-0004 Data Forms, XEP-0096 SI File Transfer, XEP-0060 PubSub, and custom extension patterns.
tags: [xmpp, sharp.xmpp, protocol, messaging, iq, xep]
---

# XMPP Communication Stack (`Sharp.Xmpp`)

## Overview
The `Sharp.Xmpp` library is a complete C# implementation of the XMPP protocol (RFC 6120/6121) with extensive XEP support. It serves as the real-time messaging backbone for Foreshow platform components.

**Location**: `/Foreshow.Helper/Opensources/Sharp.Xmpp/`

## Core Client Entry Point
`XmppClient` (`Client/XmppClient.cs`) composes all XEP extensions as lazy properties and provides:
- TCP/TLS socket connection and XML stream negotiation
- SASL authentication (PLAIN, DIGEST-MD5, SCRAM-SHA-1)
- Stanza dispatch (`<message>`, `<presence>`, `<iq>`)
- Extension registration via `CustomIqExtension` and delegate callbacks

## Protocol Extension Suite (Key XEPs)

| XEP | Name | Module | Key Files |
|-----|------|--------|-----------|
| 0004 | Data Forms | `Dataforms/` | `DataForm.cs`, `DataField.cs`, `RequestForm.cs`, `FieldList.cs`, `DataFormFactory.cs` |
| 0020 | Feature Negotiation | `XEP-0020/` | `FeatureNegotiation.cs` |
| 0030 | Service Discovery | `XEP-0030/` | `ServiceDiscovery.cs` |
| 0045 | Multi-User Chat (MUC) | `XEP-0045/` | `MucManager.cs`, `MucRoom.cs` |
| 0050 | Ad-Hoc Commands | `XEP-0050/` | `AdHocCommands.cs` |
| 0060 | Publish-Subscribe (PubSub) | `XEP-0060/` | `PubSubManager.cs`, `PubSubNode.cs` |
| 0077 | In-Band Registration | `XEP-0077/` | `InBandRegistration.cs` |
| 0095 | Stream Initiation (SOCKS5) | `XEP-0095/` | `StreamInitiation.cs` |
| 0096 | SI File Transfer | `XEP-0096/` | `SIFileTransfer.cs` |
| 0166 | Jingle | `XEP-0166/` | `Jingle.cs` |
| 0191 | Blocking Command | `XEP-0191/` | `BlockingCommand.cs` |
| 0199 | XMPP Ping | `XEP-0199/` | `Ping.cs` |
| 0202 | Entity Time | `XEP-0202/` | `EntityTime.cs` |
| 0203 | Delayed Delivery | `XEP-0203/` | `DelayedDelivery.cs` |
| 0313 | Message Archive Management (MAM) | `XEP-0313/` | `MamManager.cs` |

## Execution Flow: XEP-0096 SI File Transfer
```
OnStreamInitiationRequest (SIFileTransfer.cs)
    └─ SelectStreamMethod
        └─ Parse (FeatureNegotiation.cs)
            └─ Create (DataFormFactory.cs)
                └─ RequestForm (RequestForm.cs)
                    └─ DataForm (DataForm.cs)
                        └─ Add (FieldList.cs)
                            └─ ToXmlElement (DataField.cs) → XML payload
```
**Convergence Point**: All XEP flows converge on `Dataforms` (`FieldList` is the most-crossed symbol in the execution graph).

## Custom Extension Routing
`CustomIqExtension.cs` provides a generic IQ handler registration mechanism:
```csharp
// Register a handler for custom namespace
customIqExtension.RegisterHandler("http://foreshow.com/telemetry", 
    async (iq) => { /* handle custom telemetry IQ */ });
```
This allows proprietary payloads (e.g., FET socket telemetry) to ride the XMPP transport without modifying the core library.

## Usage Patterns
- **IM/Presence**: `XmppClient.Message`, `XmppClient.Presence` properties
- **PubSub Events**: `PubSubManager.Subscribe(node, callback)`
- **File Transfer**: `SIFileTransfer.SendFile(jid, filePath)`
- **Custom IQ**: Register handler via `CustomIqExtension`, then send via `XmppClient.SendIq()`

## Integration with FET
FET telemetry payloads are serialized as custom IQ stanzas using `CustomIqExtension`, enabling real-time socket trap and traffic count distribution to subscribed XMPP clients.

## References
- Source: `/Foreshow.Helper/Opensources/Sharp.Xmpp/`
- Architecture flows: [ARCHITECTURE.md](../ARCHITECTURE.md#key-execution-flows)
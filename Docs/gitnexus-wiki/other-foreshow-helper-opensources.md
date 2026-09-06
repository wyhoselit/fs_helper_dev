# Other — Foreshow.Helper-Opensources

# EncodingTools Module

## Purpose
Provides high-performance character encoding detection and conversion. Wraps Windows `IMultiLanguage` COM interfaces to handle legacy and multi-language text streams where standard .NET `Encoding` classes fail.

## Key Components
*   **`EncodingTools`**: Static entry point. Exposes `GetMostEfficientEncoding` and `GetMostEfficientEncodingForStream`.
*   **`IMultiLanguage` Interfaces**: COM wrappers for `IMultiLanguage`, `IMultiLanguage2`, and `IMultiLanguage3`.
*   **`tagDetectEncodingInfo`**: Struct for encoding detection results (confidence, code page, language ID).
*   **`tagMIMECPINFO`**: Metadata for code pages (description, charset names).

## Architecture
The module acts as a bridge between .NET and the native `mlang.dll` (MultiLanguage COM).

```mermaid
graph TD
    ET[EncodingTools] --> ML3[IMultiLanguage3]
    ML3 --> Native[mlang.dll]
    ET --> DetectInfo[tagDetectEncodingInfo]
    ML3 --> Enum[IEnumCodePage]
```

## Usage
### Detection
Use `EncodingTools` to identify stream encoding before reading:
```csharp
// Detect encoding from byte array
DetectEncodingInfo info;
int scores = 1;
EncodingTools.DetectInputCodepages(buffer, out info, ref scores);
Encoding enc = Encoding.GetEncoding((int)info.nCodePage);
```

### Conversion
The module supports `IStream` based conversion for large data:
```csharp
// Convert stream using IMultiLanguage2
multiLang.ConvertStringInIStream(ref mode, flags, fallback, srcEnc, dstEnc, pstmIn, pstmOut);
```

## Integration
*   **Sharp.Xmpp**: Uses `EncodingTools` to handle multi-language chat messages and outbound encoding detection.
*   **Foreshow.Helper**: Relies on these tools for robust text processing in communication layers.

## Notes
*   **Dependencies**: Requires Windows environment (COM `mlang.dll`).
*   **Performance**: Direct native calls via `MethodImplOptions.InternalCall`.
*   **Safety**: `tagDetectEncodingInfo` fix applied for `nCodePage` mapping (see `tagDetectEncodingInfo.cs` comments).
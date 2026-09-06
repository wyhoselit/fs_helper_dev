# Foreshow.Helper — Foreshow.Helper-Opensources

# Foreshow.Helper - Opensources: EncodingTools

Module provide encoding detection and text conversion tools. Wrap Windows MLang COM interfaces (`MultiLanguage.CMultiLanguageClass`) for charset detection on raw byte streams and outbound .NET strings.

```mermaid
flowchart TD
    A[Raw Bytes / Stream] --> B[EncodingTools.DetectInputCodepage]
    B --> C[IMultiLanguage2.DetectInputCodepage]
    C --> D[System.Text.Encoding Result]
    
    E[Input String] --> F[EncodingTools.DetectOutgoingEncoding]
    F --> G[IMultiLanguage3.DetectOutboundCodePage]
    G --> H[System.Text.Encoding Result]
```

---

## Key Components

### 1. `href.Utils.EncodingTools`
Static utility class. Expose high-level encoding detection, text file reading, stream wrapping.

#### Fields & Codepage Sets
* `PreferedEncodingsForStream`: ASCII, system default (if single-byte), UTF-16, plus all installed encodings with non-empty preamble.
* `PreferedEncodings`: ASCII, system default, JIS (`50220`), ISO/IBM single-byte encodings (codepage $\le 1258$), multibyte encodings, UTF-16.
* `AllEncodings`: All installed single-byte and multibyte system code pages.

#### Inbound Byte Detection APIs
* `DetectInputCodepage(byte[] input)`: Return best matching `Encoding`. Return `Encoding.Default` on COM failure or no match.
* `DetectInputCodepages(byte[] input, int maxEncodings)`: Return up to `maxEncodings` candidate encodings.
  * Buffer pad rule: If `input.Length < 256`, duplicate buffer content cyclically until size $\ge 256$ bytes. MLang detection fail on small sample size.
  * Call `IMultiLanguage2.DetectInputCodepage` with `MLDETECTCP_NONE`.

#### Outbound String Detection APIs
* `DetectOutgoingEncoding(string input)`: Detect optimal target encoding using `PreferedEncodings`.
* `DetectOutgoingStreamEncoding(string input)`: Detect target encoding using `PreferedEncodingsForStream`.
* `DetectOutgoingEncodings(string input, int[] preferedEncodings, bool preserveOrder)`: Marshal preferred codepages to unmanaged array via `Marshal.AllocCoTaskMem`. Call `IMultiLanguage3.DetectOutboundCodePage` with flags `MLDETECTF_VALID_NLS` and `MLDETECTF_PRESERVE_ORDER`.
* `GetMostEfficientEncoding(string input, int[] preferedEncodings)`: Call outbound detection. If result UTF-16 (`Encoding.Unicode`), test byte counts for `UTF7`, `UTF8`, and `Unicode`. Return encoding with lowest byte size.

#### Stream & File Helpers
* `ReadTextFile(string path)`: Open file, read bytes, call `DetectInputCodepage`, decode string with detected encoding.
* `OpenTextFile(string path)`: Open file stream, pass to `OpenTextStream`.
* `OpenTextStream(Stream stream)`: Require `stream.CanSeek == true`. Read up to 512 bytes from position 0, detect encoding via `DetectInputCodepage`, reset seek position to 0, return initialized `StreamReader(stream, detectedEncoding)`.
* `IsAscii(string data)`: Scan string characters. Return `false` if any character code $> 127$.

---

## COM Interop Layer (`MultiLanguage`)

Direct pinvoke / COM import wrappers for `mlang.dll` (CLSID `275C23E2-3747-11D0-9FEA-00AA003F8646`):

| Interface / Class | Guid | Responsibility |
|---|---|---|
| `CMultiLanguageClass` | `275C23E2-3747-11D0-9FEA-00AA003F8646` | CoClass entry point for MLang runtime |
| `IMultiLanguage` | `275C23E1-3747-11D0-9FEA-00AA003F8646` | Base charset info, codepage enumeration, string conversion |
| `IMultiLanguage2` | `DCCFC164-2B38-11D2-B7EC-00C04F8F5D9A` | Add `DetectInputCodepage` and `DetectCodepageInIStream` |
| `IMultiLanguage3` | `4E5868AB-B157-4623-9ACC-6A1D9CAEBE04` | Add `DetectOutboundCodePage` |
| `IMLangConvertCharset` | `D66D6F98-CDAA-11D0-B822-00C04FC9B31F` | Charset conversion state engine |
| `IMLangString` | `C04D65CE-B70D-11D0-B188-00AA0038C969` | Windows MLang multistring buffer interface |

---

## Memory & Resource Rules

1. Native pointer cleanup: All native buffers allocated with `Marshal.AllocCoTaskMem` freed inside `finally` blocks using `Marshal.FreeCoTaskMem`.
2. COM cleanup: `CMultiLanguageClass` instances released inside `finally` blocks using `Marshal.FinalReleaseComObject`.
3. Stream constraints: `OpenTextStream` reject non-seekable streams with `ArgumentException`. Always reset seek head to 0 after 512-byte sample read.
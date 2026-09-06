# Maintenance

# Maintenance Module

## Purpose

Generates `changelog.txt` from recent git history. Runs as a Windows batch script (`createChangelog.cmd`). Produces a formatted log with timestamps, issue references, and commit messages.

## Components

### `createChangelog.cmd`

Batch script that:
1. Sets UTF-8 code page (`chcp 65001`)
2. Deletes existing `changelog.txt`
3. Runs `git log --since=1.months --pretty=format:"%aI :: %s%n%b"` → `gitlog.txt`
4. Parses `gitlog.txt` line by line:
   - Lines starting with digit (ISO timestamp) → written directly to `changelog.txt`
   - Other lines → indented with tab + `* ` prefix
5. Cleans up `gitlog.txt`

### `changelog.txt`

Output file. Format:
```
YYYY-MM-DDTHH:MM:SS+ZZ:ZZ :: (Issue #XXX) : Project:Version [+/-!] description
    * continuation line
```

Example:
```
2016-11-09T14:16:09+08:00 :: (Issue #538) :  FsWebApp V1.1 [!] fixed OperationStatus.Message time format
```

## Usage

Run from repository root:
```cmd
createChangelog.cmd
```

Output: `changelog.txt` in same directory.

## Configuration

- `--since=1.months` — adjust in script to change history window
- Output path hardcoded to `changelog.txt`

## Dependencies

- `git` in PATH
- Windows `cmd.exe` (uses `for /F`, `findstr`, `chcp`)

## Notes

- No code integration — standalone maintenance utility
- Changelog format matches project convention: issue ref, project/version, tag (`[+]` add, `[!]` fix, `[-]` remove), description
- Script assumes git log output uses ISO 8601 timestamps (`%aI`)
# Other — createChangelog.cmd

# createChangelog.cmd

## Purpose

Generate changelog.txt from git log since last month. Format: ISO timestamp :: commit message. Indent commit bodies with tab + bullet.

## How It Works

1. Delete existing changelog.txt
2. Get git log since last month
3. Format each commit with timestamp and message
4. Indent commit bodies with tab + bullet
5. Save to changelog.txt

## Key Components

- `chcp 65001`: Set console to UTF-8
- `del changelog.txt`: Delete existing changelog
- `git log`: Get commit history
- `--since=1.months`: Filter commits from last month
- `--pretty=format`: Format output
- `%%aI :: %%s%%n%%b`: Format string (timestamp :: subject\nbody)
- `for /F`: Process each line
- `findstr`: Check if line starts with digit (commit body)
- `>> changelog.txt`: Append to changelog
- `%TAB%`: Tab character
- `*`: Bullet point

## Usage

Run from command line: `createChangelog.cmd`

## Output

changelog.txt with format:
```
2023-01-01T00:00:00+00:00 :: Commit subject
    * Commit body
2023-01-02T00:00:00+00:00 :: Another commit
    * More details
```

## Notes

- Requires git installed
- Overwrites existing changelog.txt
- Uses UTF-8 encoding
- Indents commit bodies with tab + bullet
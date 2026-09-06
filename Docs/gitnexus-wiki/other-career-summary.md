# Other — career-summary

# Career Summary Generator

## Purpose

Automated career summary generation from analyzed project data in `career/single/`. Uses AI (via `gitnexus wiki`) to synthesize a professional resume highlighting cross-project achievements, technical skills, and quantified impact.

## Architecture

```
career/summary/
├── prompt.md      # AI instructions for summary generation
├── openwiki.md    # Execution command for gitnexus wiki
└── summary.md     # Output: generated career summary (created after run)
```

## Components

### prompt.md
Defines the AI persona (senior technical resume consultant + software engineer), task objectives, and output structure:
- **Technical Skills Overview** — tiered: 精通 / 熟悉 / 使用經驗
- **Top Cross-Project Achievements** — 8-10 items, first-person, quantified, transferable
- **Professional Summary** — bilingual (Traditional Chinese ~80-120 chars, English ~80-120 words)

Constraints: must read actual files in `career/single/`, no fabrication, quantify where possible.

### openwiki.md
Execution command for `gitnexus wiki`:
```bash
gitnexus wiki --force \
  --provider openai \
  --base-url http://localhost:20128/v1 \
  --api-key sk-0f2f9cab6181444d-h2pybh-45ba0e6a \
  --model cloudfree
```
Runs against local OpenAI-compatible endpoint (port 20128). `--force` overwrites existing output.

## Usage

1. Ensure project analyses exist in `career/single/`
2. Run command from `openwiki.md` (or invoke `gitnexus wiki` with same params)
3. Output written to `career/summary/summary.md`

## Dependencies

- `gitnexus` CLI with `wiki` subcommand
- Local LLM server at `http://localhost:20128/v1` (OpenAI-compatible API)
- Valid API key for authentication

## Error Handling

- If `career/single/` is empty, AI instructed to explicitly report and stop
- `--force` flag ensures idempotent re-generation

## Integration

Standalone module. Consumes `career/single/*` analyses. Produces `summary.md` for resume/CV use. No inbound/outbound code calls.
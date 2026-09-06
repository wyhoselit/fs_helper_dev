# Other — career-single

# Other – career‑single Module

## Purpose
Store individual project resumes as markdown files with structured front‑matter. Enables automated extraction of ATS‑ready data and rendering in career portfolio.

## File Structure
```
career/
└─ single/
   ├─ Foreshow.Connector.md      # Monitoring data connector project
   ├─ Foreshow.Helper.md        # Core utility library project
   ├─ FsWebApp.md               # Distributed monitoring dashboard
   └─ openwiki.md               # Prompt for generating resume files
```

## Front‑Matter Schema (YAML)
- `type`: fixed value `ProjectResume`
- `title`: project name (string)
- `description`: short summary (string)
- `resource`: relative path to markdown file (string)
- `tags`: list of technology keywords (array of strings)

## Content Sections (required)
1. **專案概述** – name, time, type, primary goal.  
2. **技術技能** – grouped bullet lists (languages, DB, patterns, testing, monitoring, networking, tools).  
3. **我的責任與貢獻** – 6‑10 quantified bullet points, first‑person.  
4. **主要成就** – 3‑5 highlighted results with metrics.  
5. **ATS Keywords** – 10‑15 English terms for resume keyword extraction.

## Adding New Project
1. Create `career/single/<ProjectName>.md`.  
2. Copy template sections above.  
3. Fill front‑matter with accurate tags; keep `resource` pointing to file itself.  
4. Populate each section; ensure quantifiable metrics.  
5. Commit file; no code changes required.

## Consumption
- **Resume Generator** parses all `*.md` under `career/single/`.  
- Reads YAML front‑matter to index projects by tags and dates.  
- Extracts sections to populate JSON for ATS parsers or HTML for portfolio UI.  
- No runtime dependencies; pure static assets.

## Interaction with Codebase
- No internal or outgoing calls; module is data‑only.  
- External scripts (e.g., PowerShell, CI pipelines) invoke `pandoc` or custom parser to transform markdown into HTML/JSON.  
- `openwiki.md` provides a meta‑prompt that can be executed to auto‑generate missing resume files.

```mermaid
flowchart TD
    subgraph CareerSingle["career/single"]
        FC[Foreshow.Connector.md]
        FH[Foreshow.Helper.md]
        FW[FsWebApp.md]
        OW[openwiki.md]
    end
    Parser[Resume Parser] --> FC
    Parser --> FH
    Parser --> FW
    Parser --> OW
    Parser --> Output[HTML / JSON for UI / ATS]
```

## Key Components
| Component | Role | Relevant Tech |
|----------|------|---------------|
| YAML Front‑Matter | Machine‑readable metadata | YAML |
| Section Blocks | Human‑readable project description | Markdown |
| `tags` array | Keyword indexing for search & ATS | String list |
| `resource` field | Self‑reference for path resolution | Relative path |
| `openwiki.md` | Automation script trigger | Markdown prompt |

## Extensibility
- Add new categories (e.g., `certifications`) by extending front‑matter; downstream parsers must be updated accordingly.  
- Integrate with static site generators (e.g., Hugo, Jekyll) by converting front‑matter to front‑matter format they support.  

## Maintenance Checklist
- Verify each `.md` contains all five sections.  
- Ensure tags are up‑to‑date with current technology stack.  
- Run lint on markdown (e.g., `markdownlint`) to avoid syntax errors.  

---  

*End of documentation.*
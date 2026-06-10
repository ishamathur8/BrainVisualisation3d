# researcher/ — MIPR paper files

| File | What it is |
|---|---|
| `paper.tex` | The paper in **IEEE two-column conference format** (`IEEEtran`). This is the submission source. |
| `paper-draft.md` | Long-form Markdown draft (full prose, authoring notes). Source for `paper.tex`. |
| `mipr-writing-guide.md` | **Read this first.** How to turn the draft into an accepted MIPR paper (novelty, evaluation, framing, page limit, checklist). |
| `research-paper-writing-guide.md` | Earlier guide (targeted a big-data journal). Superseded for MIPR by `mipr-writing-guide.md`, but the assessment/evaluation advice still applies. |

## Build the PDF

No LaTeX toolchain is installed on this machine, so the PDF can't be generated here yet. Two ways to get it:

### Option 1 — Overleaf (easiest, no install, ~2 min)
1. Go to <https://www.overleaf.com> and sign in (free account).
2. **New Project → Upload Project**, or **Blank Project** then paste the contents of `paper.tex`.
3. Overleaf already includes `IEEEtran` — press **Recompile**. The PDF appears on the right.
4. Download the PDF (and the source) from there.

### Option 2 — Local LaTeX
Install a TeX distribution, then build:
- **MiKTeX** (Windows): <https://miktex.org/download> — installs missing packages on demand.
- Build (references are inline `\bibitem`, so no BibTeX step needed):
  ```
  pdflatex paper.tex
  pdflatex paper.tex   # second pass resolves cross-references
  ```
  Output: `paper.pdf`.

> Want me to install a local toolchain (e.g. MiKTeX or Tectonic) and generate `paper.pdf` here? Say so and
> I'll do it — it's a sizable download, so I'm leaving that decision to you.

## Before you submit
- Fill every red `\ph{...}` placeholder in `paper.tex` (search the file for `\ph{`). **Don't submit with red
  text remaining** — each one is a real value to measure or decide.
- The Evaluation/Results sections are a **study protocol**: run the study, fill the tables, switch to past
  tense. No numbers are invented in the draft.
- Confirm the MIPR **track, page limit, and blind policy** from the current Call for Papers, then trim to
  fit (see `mipr-writing-guide.md`, Part 4).

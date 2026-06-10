# How to Write This Paper for IEEE MIPR

**Target venue:** IEEE International Conference on Multimedia Information Processing and Retrieval (MIPR)
**Format:** IEEE two-column conference (the `IEEEtran` class — already set up in `paper.tex`).
**Companion files:** `paper.tex` (the draft, IEEE format) · `paper-draft.md` (the long-form source) · this guide.

> **Read Part 1 before you write anything.** It tells you what a reviewer will actually score the paper
> on. Formatting is the easy 10%; the evaluation is the 90% that decides accept vs. reject.

---

## Part 0 — Confirm the MIPR call (do this first, 15 min)

Numbers below are the common IEEE-conference defaults, **but they change every year — verify against the
current MIPR Call for Papers before you trust them:**

- [ ] **Page limit.** IEEE conference papers are commonly **6 pages including references** for full/regular
  papers, with short-paper and demo tracks (often 4 pages). MIPR has had *regular*, *short*, *industry*,
  *demo*, and *workshop* tracks — **pick the track and its page limit from the CFP.** The current draft is
  long (~8–10 pages); you will need to trim (see Part 4).
- [ ] **Template.** IEEE two-column. `paper.tex` uses `\documentclass[conference]{IEEEtran}` — correct.
  Confirm the CFP doesn't mandate a specific IEEE template version.
- [ ] **Anonymous or not.** Many MIPR tracks are **double-blind** — if so, remove author names/affiliations
  and anonymize self-citations and the repository link before submitting. (The `\ph{Author ...}` fields in
  `paper.tex` make this easy to toggle.)
- [ ] **Deadlines & track.** Abstract deadline, full-paper deadline, format checker, submission system
  (usually EasyChair/CMT). Note them: `submission deadline = [fill]`.

---

## Part 1 — Honest value assessment (what a reviewer sees)

### What you actually have (verified against the code)
A Unity 6 app rendering 3D brain anatomy + connectivity on Meta Quest (standalone) and desktop:
`TckLoader` (parses MRtrix3 `.tck`, DEC fiber coloring, 500-fiber/bundle cap), `TckDropdownManager`
(19 tracts), `NetworkDropdownManager` (5 functional-network meshes), `Labeling/` (synced 2D + world-space
billboard labels), `BrainRotate` (auto-rotation), an alpha/transparency slider, and pre-computed `.tck`
files + meshes in `StreamingAssets`.

### Rating as-is: **~3 / 10** (a polished engineering demo, not yet a research contribution)

| Axis | Where you stand |
|---|---|
| **Novelty** | VR/3D tractography viewers already exist. Your *delta* is not yet established — survey it and name it (Part 2A). |
| **Evaluation** | **None.** No user study, no benchmarks. This single gap caps the score in the low single digits at any real venue. |
| **Venue fit (MIPR = multimedia processing & retrieval)** | Defensible: you fuse *multimodal media* (streamlines + meshes + interactive immersive views) and have a real *processing/rendering* pipeline. The "retrieval" angle is weak — don't oversell it (Part 3). |
| **Technical contribution** | A viewer over pre-computed assets; no new algorithm yet. The performance characterization is your most defensible technical result. |
| **Reproducibility** | Code exists; data provenance/license undocumented. Cheap to fix. |

**Why 3 and not lower:** it works, runs untethered on Quest, uses the *standard* `.tck` format, and combines
structural + functional views. **Why not higher:** no reviewer accepts an unvalidated viewer with an
unstated novelty claim.

### The path up to ~6–7/10 (submittable)
1. **Add an evaluation** — *highest leverage, do first* (Part 2B).
2. **Establish a one-sentence novelty hook** (Part 2A).
3. **Report Quest performance numbers** — FPS vs. fiber count, frame time, load times, memory. Cheap;
   reviewers love them; and they fit MIPR's "multimedia processing" identity.

> **Bottom line:** don't write the paper around the app — write it around the *study you run on the app*.
> The app is the apparatus; the evaluation is the contribution.

---

## Part 2 — The two load-bearing sections

### 2A. Establish novelty (required)
Spend a day on prior art, then write one sentence: *"Unlike [X, Y, Z], our system is the first to ___."*
Search: `virtual reality tractography`, `immersive DTI`, `Unity neuroimaging VR`, `standalone Quest medical
visualization`, `VR neuroanatomy education`, `diffusion MRI virtual reality`.

Candidate deltas (pick **one** as the spine — the draft currently uses the first):
- **Untethered standalone delivery** — runs on consumer Quest, no PC, at interactive frame rates (back it
  with your performance numbers).
- **Dual structural + functional scene** — tracts *and* functional networks in one immersive view.
- **Interaction/labeling design** — world-space billboard labels that track structures as the brain rotates.

If you can't honestly fill the blank, move the contribution to the *evaluation* ("first to show VR-X
improves learning outcome Y"). **Re-verify the claim in `paper.tex` §II-D against a fresh 2023–2026 sweep**
— a recent standalone-Quest tractography viewer would pre-empt the "untethered" claim.

### 2B. Add an evaluation (the contribution)
Pick **one** track and design it concretely:

**Track A — Education efficacy (recommended).** Between-subjects, VR vs. 2D atlas. N = 24–40 students is a
publishable pilot. Metrics: pre/post anatomy knowledge test (primary), confidence, time-on-task, NASA-TLX,
SUS, SSQ (simulator sickness — important for VR). Analysis: ANCOVA on post-test with pre-test as covariate;
report **effect sizes + 95% CIs**, not just *p*. → This is already scaffolded in `paper.tex` §VI-A.

**Track B — Clinician/task usability.** Within-subjects; identify/trace specified tracts. N = 8–15
acceptable for a usability pilot. Metrics: task time, accuracy, SUS, interview themes.

**Always include — Performance benchmark (cheap, do regardless):** FPS vs. fibers rendered (sweep around
the 500 cap), frame time/dropped frames, memory, per-bundle load time. State exact Quest model, OS, Unity
version, stereo render mode. → Scaffolded in `paper.tex` §VI-B / §VII-B.

**IRB note:** human-subjects studies need ethics approval — **start the application now**, it's the long
pole. Anonymized education tests are often expedited/exempt; confirm with your institution.

---

## Part 3 — Framing for MIPR specifically

MIPR is about **multimedia information processing and retrieval**. Frame the paper to its identity honestly:

- **Lead with the multimedia + immersive-processing angle.** You fuse multiple media modalities
  (tractography streamlines, functional-network surface meshes, interactive 3D, world-space text overlays)
  and process them in real time within a mobile-GPU rendering budget. That is squarely "multimedia
  information processing."
- **Treat the performance characterization as a first-class result**, not an afterthought — it's the most
  MIPR-aligned technical content you have (real-time processing of large multimedia data under a device
  constraint).
- **Be careful with "retrieval."** Selecting/labeling structures is *browsing*, not content-based
  retrieval. Either (a) don't claim retrieval, or (b) if you want the angle, add a real query mechanism
  (e.g., search/filter tracts by name/region, or query by spatial proximity) and evaluate it — otherwise
  leave it out.
- **Demo/short-paper option.** If the user study won't be ready by the deadline, MIPR's **demo or short
  track** is a legitimate home for the system + performance numbers alone. Lower bar, faster path; check the
  CFP for which tracks exist this year.

> **Do not** describe the app as a big-data or analytics system, and do not claim clinical validation. See
> Part 6.

---

## Part 4 — Trimming to the IEEE page limit

The draft is long; a 6-page IEEE budget is tight. Priority order when cutting (cut from the bottom):
1. **Keep:** Abstract, Introduction (with numbered contributions), Methods/System, Evaluation, Results,
   Limitations. These are load-bearing.
2. **Compress:** Related Work — 3 tight paragraphs + the positioning sentence; don't over-review.
3. **Merge:** Discussion + Limitations can share a section; Future Work can be one paragraph.
4. **Move to supplementary:** extended protocol details, full questionnaire items, extra screenshots.
5. **Figures earn their space:** one architecture/dataflow figure + one performance plot + one results
   figure are worth more than prose. A multimedia venue rewards strong figures and a supplementary video.

Rough IEEE 6-page allocation: Abstract+Intro ~1.25 col, Related ~0.75, System/Methods ~2, Eval ~1.25,
Results ~1.25, Discussion/Limitations/Future ~1, refs ~0.5.

---

## Part 5 — Figures & media checklist (MIPR rewards media)
- [ ] Annotated screenshots: single tract, all tracts, a functional network, the dual view.
- [ ] **In-headset capture video** (supplementary) — the single strongest artifact for a multimedia venue.
- [ ] System architecture / dataflow diagram (loader → renderer → UI/labels → XR rig).
- [ ] Performance plots: FPS vs. fiber count (mark the 500 operating point); load time per bundle.
- [ ] Study-results figure: pre/post by condition with error bars; SUS/SSQ distributions.
- [ ] A figure illustrating the DEC color convention.

---

## Part 6 — Honesty guardrails (verified against the code — do NOT claim)
- ❌ **No surgical/tumor workflow.** Any tumor mesh is a static visualization asset; no resection/planning
  code exists. Call it a visualization asset / future direction at most.
- ❌ **Functional "networks" are pre-loaded meshes**, not computed fMRI connectivity. Don't imply you
  compute connectivity.
- ❌ **No big-data/analytics/AI pipeline.** No streaming or scale handling. Don't frame it as big data.
- ❌ **No content-based retrieval.** Dropdown selection is browsing (see Part 3).
- ❌ **No clinical use/validation.** Education/visualization prototype until a study says otherwise.
- ❌ **No invented numbers.** Every `\ph{...}` in `paper.tex` is a value you must measure. Don't submit
  with red text remaining.

---

## Part 7 — Submission checklist & realistic timeline (~6–10 weeks if focused)
1. [ ] Confirm MIPR track + page limit + blind policy + deadline from the CFP. *(15 min)*
2. [ ] Prior-art survey done; novelty sentence written. *(few days)*
3. [ ] IRB/ethics application submitted. *(start day 1 — long pole)*
4. [ ] Performance benchmarks collected. *(1–2 days once instrumented)*
5. [ ] User study designed, run, analyzed. *(bulk of the time)*
6. [ ] Figures + in-headset capture produced.
7. [ ] `paper.tex` filled (no red `\ph{}` left), trimmed to page limit, past-tense Results.
8. [ ] Reproducibility statement + data licensing confirmed.
9. [ ] Anonymize if double-blind; run IEEE PDF eXpress / format checker if required.

**Reality check:** without the evaluation (step 5) and novelty (step 2), expect reject. With them — or via
the demo/short track for the system+performance story — this is a credible MIPR submission.

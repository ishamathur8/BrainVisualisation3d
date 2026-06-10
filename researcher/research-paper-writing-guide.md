# Research-Paper Writing Guide — BrainVisualisation3d

**Target venue:** Special issue / journal on *Multimedia Big Data in Healthcare*
**Target category:** *Novel developments and applications of VR/AR/XR in healthcare (surgery, mental health, pain management, psychological & physical therapy)*

This is a **writing guide**, not a drafted paper. Read Part 1 honestly before investing weeks of
writing — the rating tells you what must change for this to be accepted, not just how to format it.

---

## Part 1 — Honest value assessment

### What you actually have (verified against the code)

A Unity 6 application that renders 3D brain anatomy and neural connectivity, running on Meta Quest
(OpenXR/Oculus) VR as well as desktop:

- **`TckLoader.cs`** — parses MRtrix3 `.tck` tractography files (binary Float32, NaN-delimited
  streamlines), renders each streamline as a `LineRenderer`, colors fibers by local direction
  (|x|,|y|,|z| → RGB — the standard DEC convention), and caps rendering at **500 fibers per bundle**
  for VR performance.
- **`TckDropdownManager.cs`** — UI dropdown selecting **19 white-matter tracts** (AF_L/R, CC, CST_L/R,
  FAT_L/R, IFOF_L/R, ILF_L/R, OR_L/R, SLF1–3 bilateral).
- **`NetworkDropdownManager.cs`** — toggles **5 functional-network meshes** (Auditory, Broca, CEN, DMN,
  Visual).
- **`Labeling/`** — synchronized 2D screen labels + 3D world-space billboard labels that track the
  rotating brain.
- **`BrainRotate.cs`** — continuous auto-rotation.
- **Data** — pre-computed `.tck` files and `.obj` meshes shipped in `StreamingAssets`/`Assets`.

### Rating: **3 / 10 as-is** (defensible range 2–4)

This is a **well-built engineering demo, not yet a research contribution.** A reviewer scores a paper on
the axes below — not on how polished the app feels. Here is where you stand on each:

| Axis | Current state | Why it scores where it does |
|---|---|---|
| **Novelty** | VR/3D tractography viewers already exist (Unity/VR neuro-viewers, fiber-rendering tools, web-based tractography). Your *delta* vs. prior art is **not yet established** — you haven't surveyed it. | Unestablished novelty reads as "another viewer." Low until you name what is new. |
| **Evaluation / validation** | **None.** No user study, no task metrics, no benchmarks, no clinical validation. | This is the dominant gap. For any real venue, the absence of evaluation alone caps the score in the low single digits. |
| **Venue fit (multimedia *big data*)** | A static-file viewer is thin on *both* the big-data/analytics angle **and** the validated-application angle. The XR category is legitimate (not a hard reject), but the journal's identity is *big data*. | Identity mismatch — a flag, not a footnote. See Part 3. |
| **Technical / methodological contribution** | A viewer loading pre-computed assets. No new algorithm or method. | Engineering artifact, not a method. |
| **Reproducibility** | Code exists; data provenance, licensing, and availability are undocumented. | Fixable and cheap — currently unaddressed. |

**Why 3 and not lower:** it works, it runs on standalone Quest, it uses the *standard* neuroimaging
format (`.tck`), and it combines structural (tracts) + functional (networks) views with VR interaction —
a real, non-trivial artifact. **Why not higher:** no reviewer accepts an unvalidated viewer with an
unstated novelty claim into a healthcare venue.

### The path up (this is the actionable half)

Do these three and the same artifact realistically becomes a **~6–7/10, submittable** paper:

1. **Add an evaluation** *(highest leverage — do this first)*. Either:
   - **Education-efficacy study** with neuroscience/medical students (pre/post knowledge test, VR vs.
     2D-atlas control), or
   - **Task-based usability study** with clinicians/trainees (identify-a-tract tasks, time + accuracy +
     SUS questionnaire).
2. **Establish a clear novelty hook.** Survey existing XR neuro-viewers and name your one-sentence delta
   (candidates: untethered standalone-Quest performance at full fiber detail, the *dual* structural +
   functional view in one VR scene, or the labeling/interaction design).
3. **Report Quest performance numbers.** FPS vs. fiber count, frame time, motion-to-photon latency, load
   times, memory. These are cheap to collect and reviewers love them.

> **Bottom line:** Don't write the paper around the app you have. Write it around the *study you will run
> on the app.* The app is the apparatus; the evaluation is the contribution.

---

## Part 2 — The two load-bearing sections

Everything else in the paper is formatting. These two are what stand between your artifact and an accept.

### 2A. Establish novelty (a required step, not optional)

**Task:** before writing anything, spend a day on prior art and write one sentence: *"Unlike [X, Y, Z],
our system is the first to ___."*

Search terms to run (Google Scholar, IEEE Xplore, PubMed):
`virtual reality tractography`, `VR white matter visualization`, `immersive DTI`, `Unity neuroimaging
VR`, `standalone Quest medical visualization`, `VR neuroanatomy education`, `diffusion MRI virtual
reality`.

Candidate deltas to defend (pick one and make it the spine of the paper):
- **Untethered standalone delivery** — runs on consumer Quest with no PC, at interactive frame rates,
  vs. tethered/desktop tools. (Back with your performance numbers.)
- **Dual structural + functional scene** — tracts *and* functional networks co-registered and
  toggleable in one immersive view.
- **Interaction/labeling design** — the world-space billboard labeling that tracks structures in VR.

If, after the survey, you can't honestly fill the blank, the contribution must move to the *evaluation*
(e.g., "first to show VR-X improves learning outcome Y"), not the system.

### 2B. Add an evaluation (the contribution)

Pick **one** track and design it concretely. Two low-cost templates:

**Track A — Education efficacy (recommended; easiest IRB, strongest story for this venue):**
- **Design:** between-subjects, VR app vs. 2D atlas (or textbook) control.
- **N:** 24–40 participants (students) is publishable for a pilot; power-justify if you can.
- **Metrics:** pre/post anatomy knowledge test (primary), confidence rating, time-on-task, NASA-TLX
  workload, SUS usability, simulator-sickness (SSQ — important for VR).
- **Analysis:** ANCOVA on post-test with pre-test as covariate; report effect sizes, not just p-values.

**Track B — Clinician/task usability:**
- **Design:** within-subjects; participants identify/trace specified tracts and networks.
- **N:** 8–15 trainees/clinicians acceptable for a usability pilot.
- **Metrics:** task completion time, error/accuracy, SUS, qualitative interview themes.

**Always include — Performance benchmark (cheap, do regardless of track):**
- FPS vs. number of fibers rendered (sweep below and above the 500-fiber cap).
- Frame time / dropped frames, memory footprint, `.tck` load time per bundle.
- Device: state exact Quest model, OS, Unity version, render mode (single-pass vs. multi-pass).

**IRB note:** human-subjects studies need ethics approval. Start the application *now* — it is usually the
long pole. Education studies with anonymized tests are often expedited/exempt; confirm with your
institution.

---

## Part 3 — Reframing honestly for a "Multimedia Big Data" venue

The journal's identity is *big data*; your artifact is a static-file viewer. Be deliberate about this —
reviewers will notice. Two honest options:

- **Option 1 (lower effort): Lead with the XR-healthcare-application framing.** The VR/XR category is a
  legitimate track. Position the paper as an *application* contribution, treat scale as **explicit future
  work**, and do **not** claim a big-data pipeline you don't have. Strengthen the "multimedia" angle by
  emphasizing the multimodal data you *do* fuse (tractography streamlines + functional-network meshes +
  anatomical surface + interactive media), and ship rich media artifacts (Part 5).
- **Option 2 (higher effort, better fit): Add a genuine scale element.** Stream large multi-subject
  tractograms, handle full-resolution bundles (millions of streamlines) with level-of-detail/streaming,
  or pull from a public big dataset (e.g., HCP). Then the big-data framing is earned, not claimed.

> **Do not** describe the current app as a big-data system. Claiming scale/analytics you haven't built is
> the fastest route to a desk reject from this venue specifically.

---

## Part 4 — Section-by-section outline (mapped to your project)

### Title (templates)
- *"Immersive Visualization of White-Matter Tractography and Functional Networks on Standalone VR:
  System Design and [Educational/Usability] Evaluation"*
- *"An XR Neuroanatomy Explorer for Healthcare Education: Multimodal Brain Visualization on Meta Quest"*

### Abstract (≈200 words)
Problem (neuroanatomy/connectivity is hard to grasp in 2D) → approach (standalone-VR multimodal viewer:
tracts + networks) → **key novelty** (from §2A) → **evaluation + headline result** (from §2B) →
implication. Lead with the result, not the tech.

### 1. Introduction & motivation
Why XR for neuro-education / pre-surgical *visualization*; the gap your delta fills; explicit, numbered
contributions (system, evaluation, performance characterization). State the contribution as the
*study*, not the app.

### 2. Related work
Three buckets: (a) VR/AR medical visualization, (b) tractography/DTI rendering & tools, (c) VR for
anatomy education and surgical/clinical planning. End the section with your positioning sentence from §2A.

### 3. System / Methods (describe what the code actually does)
- **Data & formats:** MRtrix3 `.tck` parsing (binary Float32, NaN-delimited streamlines, header `END`
  marker); `.obj` meshes for cortical surface and functional networks. State coordinate remapping and
  scaling.
- **Rendering:** per-streamline `LineRenderer`; **direction-encoded color (DEC)** mapping
  |direction|→RGB; the **500-fiber/bundle cap** as a VR performance trade-off (justify it, then test it
  in §performance).
- **Multimodal scene:** 19 tracts + 5 functional networks, independently toggleable; auto-rotation;
  synchronized 2D + world-space billboard labeling that tracks structures.
- **XR stack:** Unity 6, OpenXR + Oculus plugin, XR Interaction Toolkit, standalone Quest target; state
  stereo render mode.
- Include an **architecture diagram** (loader → renderer → UI/labels → XR rig).

### 4. Evaluation
Methodology from §2B: participants, design, tasks, metrics, apparatus, procedure. Pre-register if you can.

### 5. Results
Study outcomes (effect sizes, CIs) + the performance benchmark plots (FPS vs. fiber count, load times).

### 6. Discussion
What the results mean for XR in healthcare education/visualization; design lessons; threats to validity.

### 7. Limitations (state these honestly — see Part 6)
Pre-computed data (no on-device tractography), functional "networks" are static meshes, no clinical
validation, small N, no big-data pipeline.

### 8. Future work
On-device/streamed large-scale tractography; computed functional connectivity; an actual surgical-planning
workflow (tumor + tract proximity) — currently only a static `tumor_core.obj` asset; multi-subject /
big-data scaling.

### 9. Reproducibility & data availability
Unity version + package versions, repo link, data source/license for the `.tck` and `.obj` files, how to
rebuild for Quest.

---

## Part 5 — Figures & media checklist (a multimedia journal expects media)
- [ ] Annotated screenshots of each major view (single tract, all tracts, a network, dual view).
- [ ] **In-headset capture video** (supplementary) — strongest artifact for this venue.
- [ ] System architecture diagram.
- [ ] Performance plots: FPS vs. fiber count; load time per bundle.
- [ ] Study results figures: bar/box plots with error bars, SUS/SSQ distributions.
- [ ] A figure showing the DEC color convention.

---

## Part 6 — Honesty guardrails (do NOT claim)
These are verified against the codebase. Claiming any of them invites a reviewer takedown:
- ❌ **No implemented surgical/tumor workflow.** `tumor_core.obj` is a static mesh; no code references
  tumors, resection, or planning (`grep tumor|surg` in `*.cs` → nothing). At most call it a *visualization
  asset / future direction.*
- ❌ **Functional "networks" are pre-loaded meshes**, not computed functional connectivity from fMRI.
  Don't imply you compute connectivity.
- ❌ **No big-data pipeline.** No streaming, analytics, AI/ML, or scale handling. Don't frame the current
  system as big data (see Part 3).
- ❌ **No clinical use/validation.** It is an education/visualization prototype until a study says
  otherwise.

---

## Part 7 — Submission checklist & realistic timeline
Before this is submittable (rough order, ~6–10 weeks if focused):
1. [ ] Prior-art survey done; novelty sentence written. *(few days)*
2. [ ] IRB/ethics application submitted. *(start day 1 — long pole)*
3. [ ] Performance benchmarks collected. *(1–2 days once instrumented)*
4. [ ] User study designed, run, analyzed. *(bulk of the time)*
5. [ ] Figures + in-headset capture produced.
6. [ ] Draft written to the outline above; limitations stated honestly.
7. [ ] Reproducibility statement + data licensing confirmed.
8. [ ] Internal review against the journal's category scope before submitting.

**Reality check:** without at least the evaluation (step 4) and novelty (step 1), expect desk-reject or
reject-on-review. With them, this is a credible application paper for the XR-in-healthcare track.

# Phase 3 Development Next Steps

This document reviews the Phase 3 docs against the current source tree and lists the remaining development work needed before the project should move on from Phase 3.

## Reviewed inputs

- `docs/codex-onboarding.md`
- `docs/roadmap.md`
- `docs/phase-3-advanced-viewing/requirements.md`
- `docs/phase-3-advanced-viewing/design.md`
- `docs/phase-3-advanced-viewing/tasks.md`
- `src/ImageViewer.Core/Models`
- `src/ImageViewer.Core/Services`
- `src/ImageViewer.Core/ViewModels`
- `src/ImageViewer.App`
- `tests/ImageViewer.Tests`
- `tests/ImageViewer.App.Tests`

## Current source status

The source contains the major Phase 3 implementation surfaces:

- Slideshow mode, intervals, transitions, pause/resume, and advanced-mode slideshow coordination.
- Comparison mode with side-by-side and overlay layouts, image count changes, overlay opacity, layer swapping, and sync zoom/pan state.
- Command palette with fuzzy search, grouped display items, recent commands for the current session, keyboard navigation, and command execution.
- Animated GIF state, frame extraction/playback, frame controls, and GIF autoplay persistence.
- HEIC/AVIF codec detection, codec-aware file validation, codec-aware playlist scanning, and Store prompt plumbing.
- Grid and filmstrip layouts, layout persistence, grid density adjustment, layout navigation, and slideshow behavior inside layouts.
- Phase 3 settings and error categories.

Automated coverage is also broad: core unit/property tests and app integration tests exist for most Phase 3 services and view-model workflows.

## Required before Phase 3 completion

### 1. Finish the open Phase 3 checklist items

`docs/phase-3-advanced-viewing/tasks.md` still has these unchecked items:

- `23.1 Write property test for grid layout cell distribution`
- `34. Final checkpoint - Ensure all Phase 3 tests pass`
- `35. Manual testing and polish`

These should stay unchecked until completed with evidence.

Recommended work:

- Add `GridLayoutCellDistribution_*` coverage to `tests/ImageViewer.Tests/Properties/Phase3PropertyTests.cs`.
- Validate random row/column counts, canvas sizes, spacing, region count, non-negative dimensions, bounds, and row/column placement.
- Run the final checkpoint command from onboarding:

```powershell
Stop-Process -Name ImageViewer.App -Force -ErrorAction SilentlyContinue
dotnet build SpitfireImg.sln -p:Platform=x64
dotnet test SpitfireImg.sln -p:Platform=x64
```

### 2. Perform and record manual Phase 3 validation

No `TestResults/` evidence directory exists in the reviewed worktree. Phase 3 task 35 requires manual validation because many requirements are UI, focus, timing, animation, and performance behaviors that automated tests do not fully prove.

Create evidence under `TestResults/phase3-evidence/` and cover:

- Slideshow start/stop, pause/resume, interval changes, transition choices, and timer reset after manual navigation.
- Transition visuals for None, Fade, Slide, and Zoom.
- Comparison side-by-side and overlay modes, image count changes, selection, opacity, layer swapping, sync zoom, and exit behavior.
- Command palette open/close, click-outside close, category grouping, recent commands, fuzzy search, keyboard navigation, and command execution.
- GIF playback, pause, frame stepping, frame slider, non-animated GIF behavior, and navigation away from GIFs.
- HEIC and AVIF behavior with codecs available and unavailable, including non-repeating Store prompts.
- Grid layout density, selection, Enter-to-open, scrolling, wrap behavior, and performance with larger folders.
- Filmstrip focus image, thumbnail strip scrolling, thumbnail click, keyboard navigation, zoom behavior, and exit behavior.
- Full shortcut conflict pass, especially `Ctrl+F` search and `Ctrl+Shift+F` filmstrip.

### 3. Reconcile docs with source behavior

Several docs are now stale or too broad compared with the current implementation.

Required doc updates:

- `docs/phase-3-advanced-viewing/tasks.md`: Task 24 says filmstrip activation uses `Ctrl+F`; source now uses `Ctrl+Shift+F` so `Ctrl+F` remains search. Update the task text and acceptance notes.
- `docs/phase-3-advanced-viewing/requirements.md`: Requirement 15.2 and acceptance criteria 47 mention `Ctrl+F` for filmstrip. Update to the chosen shortcut or explicitly define a layout-context-only `Ctrl+F` behavior if that is still desired.
- `docs/codex-onboarding.md`: The test count says `179/179`; current source has many more tests. Replace fixed counts with the command to run, or update after the final checkpoint.
- `docs/roadmap.md`: Phase 3 is still written as candidate/draft scope. Once task 34 and 35 are complete, update it to show Phase 3 as implemented and define the next phase.
- `docs/phase-3-advanced-viewing/design.md`: Review performance language around virtualization/progressive layout loading. Source currently limits visible grid work and loads visible images, but it does not implement a dedicated virtualized grid view.

### 4. Decide whether runtime-only command recents are acceptable

The source tracks recent command palette items in `CommandPaletteState.RecentCommands`, but this is session-local state. The task text for command palette integration mentions recent command persistence in tests.

Decision needed:

- If session-only recent commands are intended, update `tasks.md` and design notes to say they are not persisted.
- If persistence is required, add a small persisted recent-command service or extend settings with recent command IDs, then add tests around reload behavior.

### 5. Validate performance claims instead of assuming them

The requirements list concrete performance targets:

- Grid layout with 9 or fewer images under 500ms.
- Comparison with 2 images under 600ms.
- Command palette search under 50ms for 200 commands.
- Sync zoom/pan under 16ms.
- Custom layouts should avoid UI blocking.

Automated tests cover command palette timing and several real-image integration paths, but Phase 3 still needs manual or measured evidence for UI responsiveness under realistic image folders.

Recommended work:

- Add a simple performance evidence note in `TestResults/phase3-evidence/`.
- Test with 1000+ playlist entries, 4K images, 6x6 grid density, and large GIFs.
- Record hardware/context in the evidence file so future regressions are comparable.

## Suggested next development phase

After Phase 3 is fully closed, the next phase should be a stabilization and release-readiness phase, not a new feature expansion phase.

Recommended Phase 4 goal:

> Prepare spitfire.img for reliable daily use by hardening installation, file association, accessibility, diagnostics, release packaging, and high-volume performance.

Candidate Phase 4 work:

- Installer or packaged distribution path.
- Windows file associations for supported image formats.
- Accessibility pass: keyboard focus visibility, screen reader labels, high contrast behavior, and reduced motion consideration.
- Settings/preferences surface for all persisted settings, not only menu entries.
- Crash and error log review workflow.
- Large-folder and high-resolution image profiling.
- Memory-pressure behavior for large GIFs, 6x6 grids, and 4-image comparison.
- Documentation cleanup: user guide, shortcut reference, troubleshooting codec installation, and release checklist.

## Immediate recommended order

1. Merge or close outstanding Phase 3 review PR work.
2. Add the missing grid layout cell distribution property test.
3. Run the final x64 build/test checkpoint.
4. Execute manual Phase 3 validation and save evidence.
5. Update the Phase 3 docs to match the source.
6. Mark task 34 and task 35 complete only after evidence exists.
7. Create Phase 4 requirements/design/tasks for stabilization and release readiness.

---
name: project-wyckoff-detector
description: Wyckoff Anomaly Detector project overview, stack, and key design decisions
metadata:
  type: project
---

**Tool 2 — Wyckoff Bar-Level Anomaly Detector**
NinjaTrader 8 indicator written in NinjaScript (C#). Plotting/annotation tool only — no signals, no automated phase classification.

**Namespace:** `NinjaTrader.NinjaScript.Indicators.Cooz`
**File:** `WyckoffAnomalyDetector.cs`
**Deploy path (NT8):** `Documents\NinjaTrader 8\bin\Custom\Indicators\Cooz\`
**Calculate mode:** `OnBarClose` — OHLCV only, no tick data

**Detections implemented:**
- Buying Climax (BC) / Selling Climax (SC) / Indeterminate Climax (CLX)
- Absorption / No Result (ABS) — high effort, low result
- Ease of Movement (EOM) — low effort, high result
- Range detection with persistent horizontal lines (RangeHigh, RangeLow, RangeMid)
- Spring (SPR) — false breakdown below range low
- Test of Spring (TEST) — within 5 bars of spring
- Upthrust (UT) — false breakout above range high
- Test of Upthrust (T-UT) — within 5 bars of upthrust

**Key design decisions:**
- Range lines persist until replaced by a new range (not erased on breakout) — user confirmed
- Phase classification (A/B/C/D/E) intentionally excluded — trader makes that call
- Labels use Color.FromArgb alpha encoding; do not set .Opacity on brush — NT8 ignores it
- Outline brush uses very low alpha (5) to preserve label shape with minimal visible border

**Build setup:**
- `.csproj` references NT8 DLLs at `C:\Program Files\NinjaTrader 8\bin\`
- Compilation/testing done inside NT8 directly (dotnet SDK not installed on laptop)
- Primary development machine is user's desktop PC; laptop is secondary

**Why:** This is one of two independent tools being built for discretionary Wyckoff trading on MES Futures. Tool 1 is a Footprint Imbalance Signal (separate project). Overlap between the two is to be assessed after both are built and tested.

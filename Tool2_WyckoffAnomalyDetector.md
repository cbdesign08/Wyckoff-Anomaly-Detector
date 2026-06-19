# Tool 2 — Wyckoff Bar-Level Anomaly Detector
**Platform:** NinjaTrader 8  
**Namespace:** `NinjaTrader.NinjaScript.Indicators.Cooz`  
**File location:** `Documents\NinjaTrader 8\bin\Custom\Indicators\Cooz\`  
**Instrument:** MES Futures  

---

## Purpose

A plotting/annotation indicator that detects Wyckoff-style bar-level anomalies using plain OHLCV data only. No bid/ask or footprint data required. Flags climax bars, effort vs. result divergences, and range/spring/test conditions directly on the chart to assist discretionary reading of Wyckoff structure.

---

## What It Does NOT Do

- No bid/ask or tick-level data — OHLCV only
- No automatic phase classification (A/B/C/D/E) — phase judgment remains with the trader
- No automated entry signals — this is a **plotting and annotation tool**, not a signal generator
- Does not replace discretionary Wyckoff analysis; it surfaces conditions for the trader to evaluate

---

## Core Computations

All computed from standard bar data (`Open`, `High`, `Low`, `Close`, `Volume`):

| Variable | Formula |
|---|---|
| Spread | `High − Low` |
| Close Location | `(Close − Low) / Spread` → 0.0 = bottom, 1.0 = top |
| Volume Average | `SMA(Volume, 20)` |
| Spread Average | `SMA(Spread, 20)` |
| ATR | `ATR(14)` — used as volatility reference |

---

## Anomaly Detection Rules

### 1. Climax Bar (Volume Climax)
Condition:
- Volume > `volumeMultiplier × volAvg` (default 2.0×)
- Spread > `spreadMultiplier × spreadAvg` (default 1.5×)

Classify by close location:
- Close in upper 30% of bar = **Buying Climax (BC)**
- Close in lower 30% of bar = **Selling Climax (SC)**
- Close in middle = **Climax — indeterminate**

### 2. Effort vs. Result Divergence
High effort, poor result:
- Volume > `volAvg × 1.5` (high effort)
- Spread < `spreadAvg × 0.75` (narrow result)
- Flag as: **Absorption / No Result**

Low effort, good result:
- Volume < `volAvg × 0.75` (low effort)  
- Spread > `spreadAvg × 1.25` (wide result)
- Flag as: **Ease of Movement**

### 3. Range Detection
A trading range exists when:
- Price has stayed within a rolling high/low band for at least `rangeLookback` bars (default 20)
- The band width is less than `rangeWidthATR × ATR` (default 3.0×)

Track:
- `rangeHigh` = highest high over the lookback
- `rangeLow` = lowest low over the lookback
- `rangeMid` = midpoint of the range

### 4. Spring Detection
Conditions (checked on bar close):
- Range has been identified
- Current bar's low pierced `rangeLow` (closed below range low at any point)
- Current bar **closes back above** `rangeLow`
- Volume on the bar is below the climax threshold (spring should be a low-volume test, not a flush)

Flag as: **Spring**

### 5. Test Detection
Conditions (within 5 bars after a Spring):
- Price revisits the Spring low area (within `testToleranceATR × ATR`, default 0.5×)
- Volume is **lower** than the Spring bar's volume
- Close holds above `rangeLow`

Flag as: **Test of Spring**

---

## Plot / Annotation Output

| Condition | Output |
|---|---|
| Buying Climax | Label above bar: "BC" |
| Selling Climax | Label below bar: "SC" |
| Absorption / No Result | Label on bar: "ABS" |
| Ease of Movement | Label on bar: "EOM" |
| Range identified | Horizontal lines at rangeHigh, rangeLow, rangeMid |
| Spring | Label below bar: "SPR" |
| Test of Spring | Label below bar: "TEST" |

---

## Configurable Properties (NT8 Properties Panel)
| Property | Default | Description |
|---|---|---|
| VolClimaxMultiplier | 2.0 | Volume multiple above average to flag climax |
| SpreadClimaxMultiplier | 1.5 | Spread multiple above average to flag climax |
| RangeLookback | 20 | Bars to define trading range boundaries |
| RangeWidthATR | 3.0 | Max range width in ATR units |
| TestToleranceTicks | 4 | Tick proximity to spring low to qualify as a test |
| EnableRangeLines | true | Draw range high/low/mid horizontal lines |

---

## Key NinjaScript Notes
- `Calculate = Calculate.OnBarClose` is sufficient — no tick data needed
- Range lines should update dynamically as new bars form
- Labels should use `Draw.Text()` with `Color.FromArgb()` for background opacity (do not set opacity directly on brush — NT8 ignores it; use alpha channel in the color itself)
- Border of text background: use very low alpha (e.g., 5) to preserve background shape while minimizing visible border

---

## Context / Design Philosophy
- Phase classification (A/B/C/D/E) is **intentionally excluded** — automated phase labeling is unreliable due to variable sequence length, volume threshold ambiguity, and negative confirmation requirements. The trader makes that call.
- The range detection + anomaly flagging is the **"where to look" layer** — it narrows attention without declaring trade direction.
- This tool is independent of Tool 1 (Footprint Imbalance Signal). Overlap between the two tools is to be assessed after both are built and tested separately.

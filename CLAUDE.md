# Wyckoff Anomaly Detector — Project Context

## What This Is
Tool 2 of a two-tool Wyckoff trading system for MES Futures on NinjaTrader 8.
A plotting/annotation indicator — no signals, no automated phase classification.
OHLCV only. Trader makes all discretionary calls.

**Namespace:** `NinjaTrader.NinjaScript.Indicators.Cooz`
**Deploy path:** `Documents\NinjaTrader 8\bin\Custom\Indicators\Cooz\`
**NT8 DLLs:** `C:\Program Files\NinjaTrader 8\bin\`

## Detections in WyckoffAnomalyDetector.cs
| Label | Condition |
|---|---|
| BC / SC / CLX | Volume + spread climax, classified by close location |
| ABS | High effort (vol), low result (spread) |
| EOM | Low effort, high result |
| RangeHigh / RangeLow / RangeMid | Rolling range lines — persist until replaced |
| SPR | Low pierces range low, closes back above |
| TEST | Revisits spring low within 5 bars, lower volume |
| UT | High pierces range high, closes back below |
| T-UT | Revisits upthrust high within 5 bars, lower volume |

## Key Design Rules
- Range lines persist until a new range replaces them — do not erase on breakout
- Labels use `Color.FromArgb()` for alpha — do not set `.Opacity` on brushes (NT8 ignores it)
- Outline brush alpha = 5 to preserve label shape with minimal visible border
- `Calculate = Calculate.OnBarClose` — no tick data needed

## Git Shorthands
- `gitbranch [name]` → create and switch to new branch
- `gitmerge` → merge current branch
- `gitcommit` → commit staged changes
- Recommend a new branch before any large code change

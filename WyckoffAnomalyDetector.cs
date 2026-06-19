#region Using declarations
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Windows;
using System.Windows.Media;
using NinjaTrader.Gui;
using NinjaTrader.Gui.Chart;
using NinjaTrader.Data;
using NinjaTrader.NinjaScript;
using NinjaTrader.NinjaScript.DrawingTools;
#endregion

namespace NinjaTrader.NinjaScript.Indicators.Cooz
{
    public class WyckoffAnomalyDetector : Indicator
    {
        private SMA  volSMA;
        private ATR  atrIndicator;

        private bool   hasRange;
        private double rangeHigh;
        private double rangeLow;

        private int    springBar;
        private double springLow;

        private int    upthrustBar;
        private double upthrustHigh;

        protected override void OnStateChange()
        {
            if (State == State.SetDefaults)
            {
                Description      = "Wyckoff bar-level anomaly detector. Flags climax bars, effort/result divergences, trading ranges, springs, upthrusts, and their tests using OHLCV data only.";
                Name             = "WyckoffAnomalyDetector";
                Calculate        = Calculate.OnBarClose;
                IsOverlay        = true;
                DisplayInDataBox = false;

                VolClimaxMultiplier    = 2.0;
                SpreadClimaxMultiplier = 1.5;
                RangeLookback          = 20;
                RangeWidthATR          = 3.0;
                TestToleranceTicks     = 4;
                EnableRangeLines       = true;
            }
            else if (State == State.DataLoaded)
            {
                volSMA       = SMA(Volume, 20);
                atrIndicator = ATR(14);
                springBar    = -1;
                upthrustBar  = -1;
                hasRange     = false;
            }
        }

        protected override void OnBarUpdate()
        {
            if (CurrentBar < Math.Max(20, RangeLookback)) return;

            double spread    = High[0] - Low[0];
            double closeLoc  = spread > 0 ? (Close[0] - Low[0]) / spread : 0.5;
            double volAvg    = volSMA[0];
            double atrVal    = atrIndicator[0];

            double spreadSum = 0;
            for (int i = 0; i < 20; i++)
                spreadSum += High[i] - Low[i];
            double spreadAvg = spreadSum / 20.0;

            DetectClimax(spread, closeLoc, volAvg, spreadAvg, atrVal);
            DetectEffortResult(spread, volAvg, spreadAvg, atrVal);
            DetectRange(atrVal);
            DetectSpring(volAvg, atrVal);
            DetectTest(atrVal);
            DetectUpthrust(volAvg, atrVal);
            DetectUpthrustTest(atrVal);
        }

        private void DetectClimax(double spread, double closeLoc, double volAvg, double spreadAvg, double atrVal)
        {
            if (Volume[0] <= VolClimaxMultiplier    * volAvg)    return;
            if (spread     <= SpreadClimaxMultiplier * spreadAvg) return;

            string tag;
            string label;
            double y;
            Brush  bg;

            if (closeLoc >= 0.7)
            {
                tag   = "BC_"  + CurrentBar;
                label = "BC";
                y     = High[0] + atrVal * 0.3;
                bg    = new SolidColorBrush(Color.FromArgb(210, 180, 30, 30));
            }
            else if (closeLoc <= 0.3)
            {
                tag   = "SC_"  + CurrentBar;
                label = "SC";
                y     = Low[0] - atrVal * 0.3;
                bg    = new SolidColorBrush(Color.FromArgb(210, 180, 30, 30));
            }
            else
            {
                tag   = "CLX_" + CurrentBar;
                label = "CLX";
                y     = High[0] + atrVal * 0.3;
                bg    = new SolidColorBrush(Color.FromArgb(210, 150, 30, 150));
            }

            DrawLabel(tag, label, 0, y, bg, 10);
        }

        private void DetectEffortResult(double spread, double volAvg, double spreadAvg, double atrVal)
        {
            bool highEffort = Volume[0] > volAvg    * 1.5;
            bool lowResult  = spread    < spreadAvg * 0.75;
            bool lowEffort  = Volume[0] < volAvg    * 0.75;
            bool highResult = spread    > spreadAvg * 1.25;

            if (highEffort && lowResult)
                DrawLabel("ABS_" + CurrentBar, "ABS", 0, High[0] + atrVal * 0.5,
                    new SolidColorBrush(Color.FromArgb(190, 30, 100, 180)), 9);
            else if (lowEffort && highResult)
                DrawLabel("EOM_" + CurrentBar, "EOM", 0, High[0] + atrVal * 0.5,
                    new SolidColorBrush(Color.FromArgb(190, 30, 160, 30)), 9);
        }

        private void DetectRange(double atrVal)
        {
            double rollingHigh = High[0];
            double rollingLow  = Low[0];
            for (int i = 1; i < RangeLookback; i++)
            {
                if (High[i] > rollingHigh) rollingHigh = High[i];
                if (Low[i]  < rollingLow)  rollingLow  = Low[i];
            }

            if (rollingHigh - rollingLow > RangeWidthATR * atrVal) return;

            // Only redraw when boundaries shift by more than one tick
            if (!hasRange
                || Math.Abs(rollingHigh - rangeHigh) > TickSize
                || Math.Abs(rollingLow  - rangeLow)  > TickSize)
            {
                rangeHigh = rollingHigh;
                rangeLow  = rollingLow;
                hasRange  = true;

                if (EnableRangeLines)
                {
                    double mid = (rangeHigh + rangeLow) / 2.0;
                    Draw.HorizontalLine(this, "RangeHigh", rangeHigh, Brushes.DodgerBlue,    DashStyleHelper.Dash, 1);
                    Draw.HorizontalLine(this, "RangeLow",  rangeLow,  Brushes.DodgerBlue,    DashStyleHelper.Dash, 1);
                    Draw.HorizontalLine(this, "RangeMid",  mid,       Brushes.CornflowerBlue, DashStyleHelper.Dot,  1);
                }
            }
        }

        private void DetectSpring(double volAvg, double atrVal)
        {
            if (!hasRange)                                      return;
            if (Low[0]    >= rangeLow)                          return;
            if (Close[0]  <= rangeLow)                          return;
            if (Volume[0] >= VolClimaxMultiplier * volAvg)      return;

            springBar = CurrentBar;
            springLow = Low[0];
            DrawLabel("SPR_" + CurrentBar, "SPR", 0, Low[0] - atrVal * 0.4,
                new SolidColorBrush(Color.FromArgb(210, 255, 165, 0)), 10);
        }

        private void DetectTest(double atrVal)
        {
            if (springBar < 0) return;

            if (CurrentBar > springBar + 5)
            {
                springBar = -1;
                return;
            }

            if (CurrentBar == springBar) return;

            int    barsAgo         = CurrentBar - springBar;
            double tolerance       = TestToleranceTicks * TickSize;
            bool   nearSpringLow   = Low[0]    <= springLow + tolerance;
            bool   lowerVolume     = Volume[0]  <  Volume[barsAgo];
            bool   holdsAboveRange = Close[0]   >  rangeLow;

            if (!nearSpringLow || !lowerVolume || !holdsAboveRange) return;

            springBar = -1;
            DrawLabel("TEST_" + CurrentBar, "TEST", 0, Low[0] - atrVal * 0.4,
                new SolidColorBrush(Color.FromArgb(210, 255, 215, 0)), 9);
        }

        private void DetectUpthrust(double volAvg, double atrVal)
        {
            if (!hasRange)                                  return;
            if (High[0]   <= rangeHigh)                     return;
            if (Close[0]  >= rangeHigh)                     return;
            if (Volume[0] >= VolClimaxMultiplier * volAvg)  return;

            upthrustBar  = CurrentBar;
            upthrustHigh = High[0];
            DrawLabel("UT_" + CurrentBar, "UT", 0, High[0] + atrVal * 0.4,
                new SolidColorBrush(Color.FromArgb(210, 255, 100, 0)), 10);
        }

        private void DetectUpthrustTest(double atrVal)
        {
            if (upthrustBar < 0) return;

            if (CurrentBar > upthrustBar + 5)
            {
                upthrustBar = -1;
                return;
            }

            if (CurrentBar == upthrustBar) return;

            int    barsAgo          = CurrentBar - upthrustBar;
            double tolerance        = TestToleranceTicks * TickSize;
            bool   nearUpthrustHigh = High[0]   >= upthrustHigh - tolerance;
            bool   lowerVolume      = Volume[0]  <  Volume[barsAgo];
            bool   holdsBelowRange  = Close[0]   <  rangeHigh;

            if (!nearUpthrustHigh || !lowerVolume || !holdsBelowRange) return;

            upthrustBar = -1;
            DrawLabel("T-UT_" + CurrentBar, "T-UT", 0, High[0] + atrVal * 0.4,
                new SolidColorBrush(Color.FromArgb(210, 255, 200, 0)), 9);
        }

        private void DrawLabel(string tag, string text, int barsAgo, double y, Brush bgBrush, int fontSize)
        {
            Draw.Text(this, tag, true, text, barsAgo, y, 0,
                Brushes.White,
                new SimpleFont("Arial", fontSize) { Bold = true },
                TextAlignment.Center,
                new SolidColorBrush(Color.FromArgb(5, 0, 0, 0)),
                bgBrush,
                100);
        }

        #region Properties

        [NinjaScriptProperty]
        [Display(Name = "Vol Climax Multiplier", GroupName = "Wyckoff Parameters", Order = 1)]
        public double VolClimaxMultiplier { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Spread Climax Multiplier", GroupName = "Wyckoff Parameters", Order = 2)]
        public double SpreadClimaxMultiplier { get; set; }

        [NinjaScriptProperty]
        [Range(5, 200)]
        [Display(Name = "Range Lookback (bars)", GroupName = "Wyckoff Parameters", Order = 3)]
        public int RangeLookback { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Range Width (ATR multiple)", GroupName = "Wyckoff Parameters", Order = 4)]
        public double RangeWidthATR { get; set; }

        [NinjaScriptProperty]
        [Range(1, 50)]
        [Display(Name = "Test Tolerance (ticks)", GroupName = "Wyckoff Parameters", Order = 5)]
        public int TestToleranceTicks { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Enable Range Lines", GroupName = "Wyckoff Parameters", Order = 6)]
        public bool EnableRangeLines { get; set; }

        #endregion
    }
}

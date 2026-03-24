#region Using declarations

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Xml.Serialization;
using NinjaTrader.Core.FloatingPoint;
using NinjaTrader.Cbi;
using NinjaTrader.Gui;
using NinjaTrader.Gui.Chart;
using NinjaTrader.Gui.Tools;
#endregion

// Anchored VWAP Drawing Tool for NinjaTrader 8
// Copyright (c) WirMachenTrader - https://www.wirmachentrader.de/
// Open Source - Free to use, modify and distribute.
//
// Installation: Copy this file to:
//   Documents\NinjaTrader 8\bin\Custom\DrawingTools\
// Then open NinjaTrader and go to: New > NinjaScript Editor > right-click > Compile

namespace NinjaTrader.NinjaScript.DrawingTools
{
    public enum VwapPriceType
    {
        HLC3,   // (High + Low + Close) / 3 — Typical Price (classic)
        OHLC4   // (Open + High + Low + Close) / 4 — Average Price
    }

    public abstract class VWAPChartMarker : DrawingTool
    {
        public double LastPrice = double.NaN;

        internal TextLocation textAlignment = TextLocation.ExtremeRight;

        [Display(ResourceType = typeof(Custom.Resource), GroupName = "NinjaScriptGeneral", Name = "Price Calculation", Order = 98, Description = "HLC3 = Typical Price, OHLC4 = Average Price")]
        public VwapPriceType PriceType { get; set; }

        [Display(ResourceType = typeof(Custom.Resource), GroupName = "NinjaScriptGeneral", Name = "NinjaScriptDrawingToolLine", Order = 99)]
        public Stroke Stroke { get; set; }

        public ChartAnchor Anchor { get; set; }
        [Display(ResourceType = typeof(Custom.Resource), GroupName = "NinjaScriptGeneral", Name = "Plot Price", Order = 99)]
        public bool PlotPrice { get; set; }

        [Display(ResourceType = typeof(Custom.Resource), GroupName = "NinjaScriptGeneral", Name = "Dot Size", Order = 100)]
        public int DotSize { get; set; }

        protected double BarWidth
        {
            get
            {
                if (AttachedTo != null)
                {
                    ChartBars chartBars = AttachedTo.ChartObject as ChartBars;
                    if (chartBars == null)
                    {
                        Gui.NinjaScript.IChartBars iChartBars = AttachedTo.ChartObject as Gui.NinjaScript.IChartBars;
                        if (iChartBars != null)
                            chartBars = iChartBars.ChartBars;
                    }
                    if (chartBars != null && chartBars.Properties.ChartStyle != null)
                        return chartBars.Properties.ChartStyle.BarWidth;
                }
                return MinimumSize;
            }
        }

        public static float MinimumSize { get { return 8f; } }

        public override IEnumerable<ChartAnchor> Anchors
        {
            get { return new[] { Anchor }; }
        }

        public override void OnCalculateMinMax()
        {
            MinValue = double.MaxValue;
            MaxValue = double.MinValue;

            if (!this.IsVisible)
                return;

            MinValue = Anchor.Price;
            MaxValue = Anchor.Price;
        }

        protected override void Dispose(bool disposing)
        {
            Stroke.RenderTarget = null;
        }

        public override Cursor GetCursor(ChartControl chartControl, ChartPanel chartPanel, ChartScale chartScale, Point point)
        {
            if (DrawingState == DrawingState.Building)
                return Cursors.Pen;
            if (DrawingState == DrawingState.Moving)
                return IsLocked ? Cursors.No : Cursors.SizeWE;

            Point anchorPointPixels = Anchor.GetPoint(chartControl, chartPanel, chartScale);
            Vector distToMouse = point - anchorPointPixels;
            return distToMouse.Length <= GetSelectionSensitivity(chartControl) ?
                IsLocked ? Cursors.Arrow : Cursors.SizeWE :
                null;
        }

        public override Point[] GetSelectionPoints(ChartControl chartControl, ChartScale chartScale)
        {
            if (Anchor.IsEditing)
                return new Point[0];

            ChartPanel chartPanel = chartControl.ChartPanels[chartScale.PanelIndex];
            Point anchorPoint = Anchor.GetPoint(chartControl, chartPanel, chartScale);
            return new[] { anchorPoint };
        }

        public double GetSelectionSensitivity(ChartControl chartControl)
        {
            return Math.Max(15d, 10d * (BarWidth / 5d));
        }

        public override bool IsVisibleOnChart(ChartControl chartControl, ChartScale chartScale, DateTime firstTimeOnChart, DateTime lastTimeOnChart)
        {
            if (DrawingState == DrawingState.Building)
                return false;
            return Anchor.Time <= lastTimeOnChart;
        }

        public override void OnMouseDown(ChartControl chartControl, ChartPanel chartPanel, ChartScale chartScale, ChartAnchor dataPoint)
        {
            switch (DrawingState)
            {
                case DrawingState.Building:
                    dataPoint.CopyDataValues(Anchor);
                    Anchor.IsEditing = false;
                    DrawingState = DrawingState.Normal;
                    IsSelected = false;
                    break;
                case DrawingState.Normal:
                    Point point = dataPoint.GetPoint(chartControl, chartPanel, chartScale);
                    if (GetCursor(chartControl, chartPanel, chartScale, point) != null)
                        DrawingState = DrawingState.Moving;
                    else
                        IsSelected = false;
                    break;
            }
        }

        public override void OnMouseMove(ChartControl chartControl, ChartPanel chartPanel, ChartScale chartScale, ChartAnchor dataPoint)
        {
            if (DrawingState != DrawingState.Moving || IsLocked && DrawingState != DrawingState.Building)
                return;
            dataPoint.CopyDataValues(Anchor);
        }

        public override void OnMouseUp(ChartControl control, ChartPanel chartPanel, ChartScale chartScale, ChartAnchor dataPoint)
        {
            if (DrawingState == DrawingState.Editing || DrawingState == DrawingState.Moving)
                DrawingState = DrawingState.Normal;
        }
    }

    /// <summary>
    /// Anchored VWAP Drawing Tool for NinjaTrader 8.
    /// Drop onto any bar in your chart to draw a VWAP line from that point forward.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Always)]
    public class VWAPDotMarker : VWAPChartMarker
    {
        protected override void OnStateChange()
        {
            if (State == State.SetDefaults)
            {
                Anchor = new ChartAnchor
                {
                    DisplayName = "Anchored VWAP",
                    IsEditing = true,
                };
                Name = "Anchored VWAP";
                Stroke = new Stroke(Brushes.Blue, 2f);
                DotSize = 12;
                PriceType = VwapPriceType.OHLC4;
            }
            else if (State == State.Terminated)
                Dispose();
        }

        double renderVWAPLine(ChartControl chartControl, ChartScale chartScale)
        {
            double lastValue = double.NaN;
            ChartPanel panel = chartControl.ChartPanels[chartScale.PanelIndex];
            NinjaTrader.Data.Bars baseBars = GetAttachedToChartBars().Bars;
            var idx = baseBars.GetBar(Anchor.Time);

            long iCumVolume = 0;
            double iCumTypicalVolume = 0;

            SharpDX.Direct2D1.PathGeometry pathGeometry = null;
            SharpDX.Direct2D1.GeometrySink geometrySink1 = null;
            pathGeometry = new SharpDX.Direct2D1.PathGeometry(NinjaTrader.Core.Globals.D2DFactory);
            geometrySink1 = pathGeometry.Open();

            for (int i = idx; i < baseBars.Count; i++)
            {
                var open = baseBars.GetOpen(i);
                var close = baseBars.GetClose(i);
                var low = baseBars.GetLow(i);
                var high = baseBars.GetHigh(i);
                var vol = baseBars.GetVolume(i);

                double typicalPrice = PriceType == VwapPriceType.OHLC4
                    ? (open + high + low + close) / 4.0
                    : (high + low + close) / 3.0;

                iCumVolume = iCumVolume + vol;
                iCumTypicalVolume = iCumTypicalVolume + (vol * typicalPrice);
                double value = iCumTypicalVolume / iCumVolume;
                lastValue = value;
                var tmpAnchor = new ChartAnchor(
                    baseBars.BarsPeriod.BarsPeriodType.ToString() == "Day" ? baseBars.GetSessionEndTime(i) : baseBars.GetTime(i), 
                    value, i, chartControl);
                Point pixelPoint = tmpAnchor.GetPoint(chartControl, panel, chartScale);
                var v = new SharpDX.Vector2((float)pixelPoint.X, (float)pixelPoint.Y);
                if (i == idx)
                {
                    Anchor.Price = value;
                    geometrySink1.BeginFigure(v, SharpDX.Direct2D1.FigureBegin.Hollow);
                }
                else
                {
                    geometrySink1.AddLine(v);
                }
            }

            geometrySink1.EndFigure(SharpDX.Direct2D1.FigureEnd.Open);
            geometrySink1.Close();
            RenderTarget.DrawGeometry(pathGeometry, Stroke.BrushDX, Stroke.Width, Stroke.StrokeStyle);
            pathGeometry.Dispose();

            return lastValue;
        }

        public override void OnRender(ChartControl chartControl, ChartScale chartScale)
        {
            if (Stroke == null)
                return;
            Stroke.RenderTarget = RenderTarget;

            if (Anchor.IsEditing)
                return;

            ChartPanel panel = chartControl.ChartPanels[chartScale.PanelIndex];

            RenderTarget.AntialiasMode = SharpDX.Direct2D1.AntialiasMode.PerPrimitive;

            float radius = Math.Max(DotSize, MinimumSize);
            LastPrice = renderVWAPLine(chartControl, chartScale);
            Point pixelPoint = Anchor.GetPoint(chartControl, panel, chartScale);
            SharpDX.Direct2D1.Brush tmpBrush = IsInHitTest ? chartControl.SelectionBrush : Stroke.BrushDX;
            RenderTarget.FillEllipse(new SharpDX.Direct2D1.Ellipse(new SharpDX.Vector2((float)pixelPoint.X, (float)pixelPoint.Y), radius, radius), tmpBrush);
            if (IsInHitTest)
            {
                tmpBrush = chartControl.SelectionBrush;
                if (tmpBrush != null)
                    RenderTarget.DrawEllipse(new SharpDX.Direct2D1.Ellipse(new SharpDX.Vector2((float)pixelPoint.X, (float)pixelPoint.Y), radius, radius), tmpBrush);
            }

            if (PlotPrice)
            {
                double value = LastPrice;
                NinjaTrader.Data.Bars baseBars = GetAttachedToChartBars().Bars;
                var tmpAnchor = new ChartAnchor(baseBars.GetTime(baseBars.Count - 1), value, baseBars.Count - 1, chartControl);
                Point lastPoint = tmpAnchor.GetPoint(chartControl, panel, chartScale);
                double priceY = lastPoint.Y;

                float lineStartX = (float)lastPoint.X;
                float lineEndX = (float)(lastPoint.X + 10);

                lastPoint.X = lineEndX;
                DrawPriceText(lastPoint, value, chartControl, panel, chartScale);
            }

            // Notify companion indicator to update price markers on Y-axis
            foreach (var ind in chartControl.Indicators)
            {
                if (ind is NinjaTrader.NinjaScript.Indicators.AnchoredVWAPPrices)
                {
                    var priceInd = ind as NinjaTrader.NinjaScript.Indicators.AnchoredVWAPPrices;
                    priceInd.RefreshPrices(null, null);
                }
            }
        }

        private string GetPriceString(double price, ChartBars chartBars)
        {
            return chartBars.Bars.Instrument.MasterInstrument.FormatPrice(price);
        }

        private void DrawPriceText(Point point, double price, ChartControl chartControl, ChartPanel chartPanel, ChartScale chartScale)
        {
            if (textAlignment == TextLocation.Off)
                return;

            ChartBars chartBars = GetAttachedToChartBars();

            if (chartBars == null)
                return;

            string priceString = GetPriceString(price, chartBars);
            Stroke color = Stroke;

            SimpleFont wpfFont = chartControl.Properties.LabelFont ?? new SimpleFont();
            SharpDX.DirectWrite.TextFormat textFormat = wpfFont.ToDirectWriteTextFormat();
            textFormat.TextAlignment = SharpDX.DirectWrite.TextAlignment.Leading;
            textFormat.WordWrapping = SharpDX.DirectWrite.WordWrapping.NoWrap;
            SharpDX.DirectWrite.TextLayout textLayout = new SharpDX.DirectWrite.TextLayout(Core.Globals.DirectWriteFactory, priceString, textFormat, chartPanel.H, textFormat.FontSize);

            RenderTarget.DrawTextLayout(new SharpDX.Vector2((float)point.X + 5, (float)point.Y - textFormat.FontSize / 2), textLayout, color.BrushDX, SharpDX.Direct2D1.DrawTextOptions.NoSnap);
        }

        public override bool SupportsAlerts { get { return true; } }

        public override IEnumerable<AlertConditionItem> GetAlertConditionItems()
        {
            yield return new AlertConditionItem
            {
                Name = "VWAP",
                ShouldOnlyDisplayName = true,
            };
        }

        public override bool IsAlertConditionTrue(
            AlertConditionItem conditionItem, 
            Condition condition, 
            ChartAlertValue[] values, 
            ChartControl chartControl, 
            ChartScale chartScale)
        {
            if (values.Length < 1)
                return false;
            ChartPanel chartPanel = chartControl.ChartPanels[PanelIndex];
            double barVal = values[0].Value;
            double lineVal = LastPrice;

            switch (condition)
            {
                case Condition.Equals:        return barVal == lineVal;
                case Condition.NotEqual:      return barVal != lineVal;
                case Condition.Greater:       return barVal > lineVal;
                case Condition.GreaterEqual:  return barVal >= lineVal;
                case Condition.Less:          return barVal < lineVal;
                case Condition.LessEqual:     return barVal <= lineVal;
                case Condition.CrossAbove:
                case Condition.CrossBelow:
                    Predicate<ChartAlertValue> predicate = v =>
                    {
                        if (condition == Condition.CrossAbove)
                            return v.Value > lineVal;
                        return v.Value < lineVal;
                    };
                    return MathHelper.DidPredicateCross(values, predicate);
            }
            return false;
        }
    }
}

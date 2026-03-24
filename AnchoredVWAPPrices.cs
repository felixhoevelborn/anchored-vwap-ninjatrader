#region Using declarations

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Windows.Input;
using System.Windows.Media;
using NinjaTrader.Cbi;
using NinjaTrader.Data;
using NinjaTrader.Gui;
using NinjaTrader.Gui.Chart;
using NinjaTrader.NinjaScript.DrawingTools;
#endregion

// Anchored VWAP Price Markers for NinjaTrader 8
// Companion indicator for the Anchored VWAP Drawing Tool.
// Displays VWAP price labels on the Y-axis for up to 9 simultaneous VWAPs.
//
// Copyright (c) WirMachenTrader - https://www.wirmachentrader.de/
// Open Source - Free to use, modify and distribute.
//
// Installation: Copy this file to:
//   Documents\NinjaTrader 8\bin\Custom\Indicators\
// Then open NinjaTrader and go to: New > NinjaScript Editor > right-click > Compile
//
// Usage: Add this indicator to your chart, then use the Anchored VWAP drawing tool.
//        Price labels will automatically appear on the Y-axis for each VWAP you draw.

namespace NinjaTrader.NinjaScript.Indicators
{
    public class AnchoredVWAPPrices : Indicator
    {
        protected override void OnStateChange()
        {
            if (State == State.SetDefaults)
            {
                Description = "Displays VWAP price labels on the Y-axis for Anchored VWAP drawing tools.";
                Name = "Anchored VWAP Prices";
                Calculate = Calculate.OnPriceChange;
                IsOverlay = true;

                AddPlot(new Stroke(Brushes.Blue, 2), PlotStyle.Line, "VWAP1");
                AddPlot(new Stroke(Brushes.Blue, 2), PlotStyle.Line, "VWAP2");
                AddPlot(new Stroke(Brushes.Blue, 2), PlotStyle.Line, "VWAP3");
                AddPlot(new Stroke(Brushes.Blue, 2), PlotStyle.Line, "VWAP4");
                AddPlot(new Stroke(Brushes.Blue, 2), PlotStyle.Line, "VWAP5");
                AddPlot(new Stroke(Brushes.Blue, 2), PlotStyle.Line, "VWAP6");
                AddPlot(new Stroke(Brushes.Blue, 2), PlotStyle.Line, "VWAP7");
                AddPlot(new Stroke(Brushes.Blue, 2), PlotStyle.Line, "VWAP8");
                AddPlot(new Stroke(Brushes.Blue, 2), PlotStyle.Line, "VWAP9");
            }
        }

        /// <summary>
        /// Called by the Anchored VWAP Drawing Tool to trigger a price update.
        /// </summary>
        public void RefreshPrices(object sender, MouseButtonEventArgs e)
        {
            TriggerCustomEvent((o) =>
            {
                UpdatePrices();
                ForceRefresh();
            },
            0, e);
        }

        protected override void OnBarUpdate()
        {
            if (CurrentBar > Bars.Count - 2)
            {
                UpdatePrices();
            }
        }

        private void UpdatePrices()
        {
            int idx = 0;
            foreach (DrawingTool draw in DrawObjects.ToList())
            {
                if (draw is VWAPChartMarker)
                {
                    var vwap = draw as VWAPChartMarker;
                    if (idx < Plots.Length)
                    {
                        if (!double.IsNaN(vwap.LastPrice))
                        {
                            if (Values[idx][0] != vwap.LastPrice)
                            {
                                for (int i = 0; i < 45; i++)
                                {
                                    Values[idx][i] = vwap.LastPrice;
                                }
                            }
                        }
                    }
                    idx++;
                }
            }
        }

        protected override void OnRender(ChartControl chartControl, ChartScale chartScale)
        {
            // Hide the plot lines but keep the Y-axis price markers visible
            int[] savedOpacity = new int[Plots.Length];
            for (int i = 0; i < Plots.Length; i++)
            {
                savedOpacity[i] = Plots[i].Opacity;
                Plots[i].Opacity = 0;
            }

            base.OnRender(chartControl, chartScale);

            for (int i = 0; i < Plots.Length; i++)
            {
                Plots[i].Opacity = savedOpacity[i];
            }
        }
    }
}

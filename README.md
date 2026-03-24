# Anchored VWAP for NinjaTrader 8

A free, open-source Anchored VWAP drawing tool and companion indicator for NinjaTrader 8.

**Draw a VWAP from any anchor point on your chart** — session open, swing high/low, news event, or any bar you choose. The companion indicator automatically displays the current VWAP price as a label on the Y-axis, so you always know exactly where your VWAPs are trading.

---

## Why We Made This Open Source

For several years, we sold this tool as a commercial product at [WirmachenTrader](https://www.wirmachentrader.de/). It was license-protected, and paying customers received updates and support through our platform.

We've decided to release it as open source — free for everyone, forever.

**Why?** Because we believe the trading community benefits more from tools being freely available than from us extracting recurring revenue from them. Anchored VWAP is a well-understood concept, and traders shouldn't have to pay for access to it. We'd rather spend our energy building new things than maintaining a paywall around this one.

**What this means for you:**
- Free to use, forever
- Free to modify and improve
- Free to share

**What this does not mean:**
- You may **not** sell this code or any derivative of it as a commercial product
- You may **not** bundle it into a paid indicator suite or resell it in any form

This is enforced by the [GNU General Public License v3.0](LICENSE). If you build on this code, your work must also be open source under the same license. That's the deal.

---

## Components

| File | Type | Install Path |
|------|------|--------------|
| `VWAPDrawingTool.cs` | Drawing Tool | `Documents\NinjaTrader 8\bin\Custom\DrawingTools\` |
| `AnchoredVWAPPrices.cs` | Indicator | `Documents\NinjaTrader 8\bin\Custom\Indicators\` |

The **Drawing Tool** lets you anchor a VWAP to any bar on the chart by clicking. Multiple VWAPs can be drawn simultaneously.

The **Prices Indicator** is a companion that reads the active VWAP drawing tools on your chart and renders their current price as a label on the Y-axis. It displays up to 9 price labels per chart. Add it to any chart where you use the drawing tool.

---

## Installation

### Fresh Installation

> **Close NinjaTrader before copying the files.**

1. Copy `VWAPDrawingTool.cs` to:
   ```
   Documents\NinjaTrader 8\bin\Custom\DrawingTools\
   ```

2. Copy `AnchoredVWAPPrices.cs` to:
   ```
   Documents\NinjaTrader 8\bin\Custom\Indicators\
   ```

3. In NinjaTrader: **New → NinjaScript Editor**, then right-click in the editor and select **Compile**.

4. Restart NinjaTrader (or reload scripts).

The drawing tool will appear in your drawing tools toolbar. The indicator can be added via **Indicators → Anchored VWAP Prices**.

---

### Upgrading from the Previous Licensed Version

If you previously purchased this tool, you will see an **"Invalid License"** error after your license expires or is revoked. This happens because we have discontinued our license provider as part of this transition.

To switch to the open-source version:

1. **Remove the old version:**
   - In NinjaTrader: **Tools → Remove NinjaScript Assembly**
   - Remove any entries related to Anchored VWAP / VWAPDrawingTool

2. **Delete the old files** from your NinjaTrader Custom folders:
   - `Documents\NinjaTrader 8\bin\Custom\DrawingTools\` — delete the old VWAP drawing tool file
   - `Documents\NinjaTrader 8\bin\Custom\Indicators\` — delete the old VWAP prices indicator file

3. **Follow the fresh installation steps above.**

4. Re-add the drawing tool and indicator to your charts.

A detailed step-by-step guide with screenshots is included in `AnchoredVWAP_Installation_Guide.pdf`.

---

## Usage

1. Select the **Anchored VWAP** tool from the drawing tools toolbar.
2. Click on any bar to set the anchor point — the VWAP will calculate forward from that point.
3. Add the **Anchored VWAP Prices** indicator to your chart to see price labels on the Y-axis.

**Price calculation options** (configurable per VWAP instance):
- `OHLC4` — Average Price: `(Open + High + Low + Close) / 4` (default)
- `HLC3` — Typical Price: `(High + Low + Close) / 3`

**Settings** (right-click a VWAP line → Properties):

| Setting | Description |
|---------|-------------|
| Price Calculation | `OHLC4` or `HLC3` — see above |
| Plot Price | Show/hide the price label at the end of the VWAP line |
| Dot Size | Size of the anchor point marker (default: 12) |
| Line | Color, width, and style of the VWAP line |

**Alerts:** Right-click any VWAP line and select **Alert** to use NinjaTrader's built-in alert system for price crossing above or below a VWAP level.

---

## License

GNU General Public License v3.0 — see [LICENSE](LICENSE).

You are free to use, study, modify, and distribute this software. Any derivative work must be distributed under the same GPLv3 license. **Commercial sale of this software or any derivative is not permitted.**

---

© [WirmachenTrader](https://www.wirmachentrader.de/)

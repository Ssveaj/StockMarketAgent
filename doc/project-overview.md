# Project Overview

## StockMarket Analysis Agent

A .NET 8 Windows Forms application for Swedish stock market analysis, built for **swing and long-term trading** (weeks to months). The system fetches financial data from the **Börsdata API**, runs fundamental and technical analysis engines, generates buy/sell signals, and exports AI-ready PDF reports.

---

## Technology Stack

| Component | Technology |
|---|---|
| Runtime | .NET 8 |
| UI | Windows Forms (`net8.0-windows`) |
| Charts | ScottPlot.WinForms 5.0.55 |
| PDF Generation | iText7 + iText7.pdfhtml |
| JSON | System.Text.Json (all deserialization) |
| DI | Microsoft.Extensions.DependencyInjection |
| Configuration | Microsoft.Extensions.Configuration (JSON) |
| Data Source | Börsdata REST API (Swedish financial data) |

---

## Solution Structure

```
StockMarketAgent.sln
├── Core/                          # Domain logic, models, interfaces (net8.0)
├── Infrastructure/                # HTTP adapter for Börsdata API (net8.0)
└── StockMarketForm/               # WinForms UI + composition root (net8.0-windows)
```

---

## Key Capabilities

| Feature | Description |
|---|---|
| Stock Screening | Browse and search all Börsdata instruments (Swedish markets) |
| Fundamental Analysis | FA Score (0–50) from KPIs, reports, ROIC, margins, CAGR, debt |
| Technical Analysis | TA Score (0–100) from MA40/MA200, RSI, ATR, volume, Weinstein stages |
| Signal Generation | Centralized engine combining FA + TA into actionable signals (StrongBuy → Avoid) |
| Kavastu Engine | Separate rule-based buy/sell check using only TA primitives |
| Sector-Adjusted Scoring | FA thresholds adjusted per sector (Tech, Finance, Healthcare, etc.) |
| Position Management | Trailing stops, scale-out rules, early warning flags for open positions |
| Report/Dividend Warnings | Blocks buy signals when earnings report is within 5 days |
| PDF Export | Generates HTML → PDF reports designed to be fed into AI assistants for further analysis |

---

## How to Run

1. The application reads API configuration from an **embedded resource** `Endpoints.json` in the `StockMarketForm` project. This file contains the Börsdata base URL and API key.
2. `Program.cs` is the **composition root** — it loads configuration, registers all services in `ServiceCollection`, and launches `StockMarketForm`.
3. All DI registrations happen in `Program.cs` — use cases are scoped, metadata services are singletons (cached).

# Architecture

## Clean Architecture Overview

The solution follows Clean Architecture with an **inward dependency rule**: outer layers depend on inner layers, never the reverse.

```
┌─────────────────────────────────────────────────┐
│  StockMarketForm (UI)                          │
│  - StockMarketForm (main view)                  │
│  - Program.cs (composition root / DI)           │
│  - Endpoints.json (embedded config)             │
├─────────────────────────────────────────────────┤
│  Infrastructure                                 │
│  - HttpRequestSender (IHttpRequestSender impl)  │
├─────────────────────────────────────────────────┤
│  Core (domain center)                           │
│  - Interfaces/ (ports)                          │
│  - UseCases/ (application logic)                │
│  - Helpers/ (stateless analysis engines)         │
│  - Models/ (domain + response DTOs)             │
│  - Enums/                                       │
└─────────────────────────────────────────────────┘
```

**Dependency direction:**
- `StockMarketForm` → `Core` + `Infrastructure`
- `Infrastructure` → `Core`
- `Core` → nothing (zero infrastructure references)

---

## Core Layer

The Core project has **no infrastructure dependencies**. It contains all domain logic, models, and interface definitions.

### Interfaces (Ports)

| Interface | Purpose |
|---|---|
| `IHttpRequestSender` | Sends HTTP requests to Börsdata API. Single method: `ExecuteSender(SenderOptions, string urlParams)` |
| `IStockMarketUseCase` | Fetches list of all Börsdata instruments |
| `IGetStockPricesUseCase` | Fetches OHLCV price data for an instrument |
| `IGetStockKPIUseCase` | Fetches KPI summary for an instrument |
| `IGetStockReportUseCase` | Fetches annual/quarterly/R12 reports for an instrument |
| `IGetShortsUseCase` | Fetches short-selling data |
| `IGetInsidersUseCase` | Fetches insider transaction data |
| `IGetMetadataUseCase` | Fetches branches, sectors, markets, stock splits (cached) |
| `IGetCalendarUseCase` | Fetches report calendar and dividend calendar |
| `IFileConversionUseCase` | Converts HTML string to customized PDF |

### Use Cases

Thin orchestrators that call `IHttpRequestSender`, deserialize JSON responses, and return typed models. Pattern:

```
UseCase.ExecuteUseCaseAsync(params)
  → HttpRequestSender.ExecuteSender(SenderOptions.X, urlParams)
  → JsonSerializer.Deserialize<ResponseType>(content)
  → return typed result
```

Notable use cases:
- **`GetMetadataUseCase`** — Caches branches, sectors, markets, and stock splits in memory after first fetch.
- **`FileConversionUseCase`** — Uses iText7 to convert HTML → PDF with custom headers/footers.

### Helpers (Stateless Analysis Engines)

All helpers are **static classes** with a primary entry method (`Build()` or `Evaluate()` or `Calculate()`). They contain the core analysis logic.

| Helper | Entry Method | Input → Output |
|---|---|---|
| `BorsdataFundamentalEngineHelper` | `Build(reports, kpis, ticker)` | Reports + KPIs → `FundamentalModel` |
| `BorsdataTechnicalEngineHelper` | `Build(priceData)` | Price data → `TechnicalIndicatorsModel` |
| `SignalEngineHelper` | `Calculate(f, t, nextReportDate?, ...)` | FA + TA models → `SignalResult` |
| `KavastuEngineHelper` | `Evaluate(f, t)` | FA + TA models → `KavastuModel` |
| `SectorAdjustedFAScoreHelper` | Adjusts FA thresholds | Instrument metadata → adjusted score |
| `PositionAdvisorHelper` | `Analyze(buyPrice, shares, ...)` | Position data + models → `PositionAnalysis` |
| `ReportWarningHelper` | `AnalyzeReportRisk(nextReportDate)` | Date → `ReportWarning` |
| `PdfHtmlBuilder` | `Build(company, f, t, reports, ...)` | All models → HTML string |

### Models

**Domain models** (in `Core/Models/`):
- `FundamentalModel` — FA Score, KPI values, margins, ROIC, CAGR, data quality flags
- `TechnicalIndicatorsModel` — TA Score, MA levels, RSI, ATR, volume metrics, risk score
- `SignalResult` — Signal type, text, reasoning, R/R ratio, stop/target levels
- `KavastuModel` — Simple buy/hold decision with reason
- `PositionAnalysis` — Trailing stop, P/L, recommended action for open positions
- `PositionSizeRecommendation` — Risk-adjusted position sizing output (defined in `Core/Models/`)
- `EarlyWarningFlags` — Warning flag collection with scored severity (defined in `Core/Models/`)
- `CagrQuality` — CAGR reliability metadata: data points, year span, IsReliable (defined in `FundamentalModel.cs`)
- `TrendModel` — Revenue/EBIT/FCF/Margin trend directions (defined in `FundamentalModel.cs`)
- `SectorThresholds` — Per-sector FA scoring thresholds
- `ReportWarning` — Report-proximity warning
- `PdfConversionViewCoreModel` — PDF byte output wrapper

**Response DTOs** (in `Core/Models/ResponseModel/`):
- `BorsdataInstrumentResponse` / `BorsInstrument`
- `BorsdataStockPriceResponse` / `StockPriceList` (D/H/L/C/O/V)
- `BorsdataKpiResponse` / `BorsdataKpiItem` / `KpiValue`
- `BorsdataReportResponse` / `Report` (full income statement + balance sheet + cash flow)
- `BorsdataShortsResponse`, `BorsdataInsidersResponse`
- `BorsdataBranchesResponse`, `BorsdataSectorsResponse`, `BorsdataMarketsResponse`
- `BorsdataKpiHistoryResponse`, `BorsdataStockSplitsResponse`
- `BorsdataReportCalendarResponse`

### Enums

| Enum | Values |
|---|---|
| `SenderOptions` | 13 values mapping to Börsdata API endpoints |
| `SignalType` | `StrongBuy`, `MomentumBuy`, `Buy`, `BuyWithRisk`, `BuyOnDip`, `Watch`, `Hold`, `Neutral`, `Avoid` |
| `SectorType` | `Technology`, `Healthcare`, `Finance`, `RealEstate`, `Industrial`, `Consumer`, `Energy`, `Materials`, `Utilities`, `Telecom`, `Investment`, `Biotech`, `Unknown` |
| `MarketRegime` | `Bull`, `Bear`, `Neutral` |
| `WarningLevel` | `None`, `Safe`, `Info`, `Warning`, `Danger` |
| `PositionAction` | `StrongSell`, `Sell`, `ReducePosition`, `Hold`, `AddOnDip`, `StrongBuy` |

---

## Infrastructure Layer

Contains a **single class**: `HttpRequestSender` implementing `IHttpRequestSender`.

- Reads `ApiConfiguration:Borsdata:BaseUrl` and `ApiConfiguration:Borsdata:ApiKey` from `IConfiguration`
- Routes 13 endpoints via `SenderOptions` switch
- Constructs URLs with `authKey` query parameter
- Creates a new `HttpClient` per request (note: not using `IHttpClientFactory`)
- Returns raw `HttpResponseMessage` to callers

---

## UI Layer (StockMarketForm)

### Program.cs — Composition Root

1. Loads `Endpoints.json` from embedded assembly resources
2. Builds `IConfiguration` from the JSON stream
3. Registers all services in `ServiceCollection`:
   - `IConfiguration` → singleton
   - Use cases → scoped
   - `IHttpRequestSender` → scoped
   - Metadata services → singleton (caching)
4. Resolves `StockMarketForm` with all dependencies via constructor injection

### StockMarketForm — Main Application Form

**Layout** (from `StockMarketForm.Designer.cs`):
- `splitContainer1`: Left panel (data) / Right panel (analysis)
  - Left: `splitContainer2` — Top: company grid (`borsdatagridview`) / Bottom: `splitContainer3`
    - `splitContainer3`: Tabs (`RowDataTab`) / Search + buttons
      - Tabs: Kursgraf, P/E-historik, Kursdata, Nyckeltal (KPI), Rapporter
  - Right: `splitContainer6` — Top: `splitContainer7` (TA table / FA table) / Bottom: Conclusion table

**Key interactions:**
1. `StockMarketForm_Load` → calls `IStockMarketUseCase` to populate company grid
2. `borsdatagridview_CellClick` → fetches prices, KPIs, reports, shorts for selected instrument; shows data in grids and charts
3. `btnAnalysis_Click` → runs `BorsdataFundamentalEngineHelper.Build()` + `BorsdataTechnicalEngineHelper.Build()` + `SignalEngineHelper.Calculate()` + `KavastuEngineHelper.Evaluate()`; displays results in TA/FA/Conclusion tables
4. `btnAddPdf_Click` → generates HTML via `PdfHtmlBuilder.Build()`, converts to PDF via `IFileConversionUseCase`

# Data Source — Börsdata API

## Overview

All financial data comes from the **Börsdata API**, a Swedish financial data provider covering stocks listed on Nasdaq Stockholm, First North, and Spotlight. Authentication uses an `authKey` query parameter appended to every request.

---

## Configuration

API settings are stored in `Endpoints.json` (embedded resource in `StockMarketForm`):

```json
{
  "ApiConfiguration": {
    "Borsdata": {
      "BaseUrl": "<base-url>",
      "ApiKey": "<api-key>"
    }
  }
}
```

Loaded via `IConfiguration` at startup and injected into `HttpRequestSender`.

---

## Endpoint Mapping

All requests route through `HttpRequestSender.ExecuteSender(SenderOptions, urlParams)`.

| SenderOptions Enum | HTTP URL Pattern | Response Model |
|---|---|---|
| `GetBorsdataInstruments` | `{base}/instruments?authKey={key}` | `BorsdataInstrumentResponse` |
| `GetBorsdataPrices` | `{base}/{urlParams}?authKey={key}` | `BorsdataStockPriceResponse` |
| `GetBorsdataKpi` | `{base}/{urlParams}?authKey={key}` | `BorsdataKpiResponse` |
| `GetReport` | `{base}/{urlParams}?authKey={key}` | `BorsdataReportResponse` |
| `GetBorsdataShorts` | `{base}/holdings/shorts?authKey={key}` | `BorsdataShortsResponse` |
| `GetBorsdataBranches` | `{base}/branches?authKey={key}` | `BorsdataBranchesResponse` |
| `GetBorsdataSectors` | `{base}/sectors?authKey={key}` | `BorsdataSectorsResponse` |
| `GetBorsdataMarkets` | `{base}/markets?authKey={key}` | `BorsdataMarketsResponse` |
| `GetBorsdataKpiHistory` | `{base}/{urlParams}?authKey={key}` | `BorsdataKpiHistoryResponse` |
| `GetBorsdataStockSplits` | `{base}/instruments/StockSplits?authKey={key}` | `BorsdataStockSplitsResponse` |
| `GetBorsdataReportCalendar` | `{base}/{urlParams}&authKey={key}` | `BorsdataReportCalendarResponse` |
| `GetBorsdataDividendCalendar` | `{base}/{urlParams}&authKey={key}` | Calendar items |
| `GetBorsdataInsiders` | `{base}/{urlParams}&authKey={key}` | `BorsdataInsidersResponse` |

**Note:** Some endpoints use `?authKey=` and others use `&authKey=` depending on whether `urlParams` already contains query parameters.

---

## Use Case → Endpoint Mapping

| Use Case | SenderOption | URL Params Example |
|---|---|---|
| `StockMarketUseCase` | `GetBorsdataInstruments` | (none) |
| `GetStockPriceUseCase` | `GetBorsdataPrices` | `instruments/{insId}/stockprices` |
| `GetStockKPIUseCase` | `GetBorsdataKpi` | `instruments/{insId}/kpis` (varies) |
| `GetStockReportUseCase` | `GetReport` | `instruments/{insId}/reports` (varies) |
| `GetShortsUseCase` | `GetBorsdataShorts` | (none — fetches all, filters by insId) |
| `GetMetadataUseCase` | Multiple | Branches, sectors, markets, stock splits |
| `GetCalendarUseCase` | `GetBorsdataReportCalendar` / `GetBorsdataDividendCalendar` | Calendar-specific params |
| `GetInsidersUseCase` | `GetBorsdataInsiders` | Instrument-specific params |

---

## Key Response Models

### `BorsInstrument`
```
InsId, Ticker, Name, Isin, SectorId, MarketId, BranchId, CountryId, ListingDate, StockPriceCurrency, ReportCurrency
```

### `StockPriceList` (OHLCV)
```
D (date string), H (high), L (low), C (close), O (open), V (volume)
```

### `KpiValue`
```
Y (year), P (period), V (value)
```

Known KPI IDs used in the codebase:
| ID | KPI | Unit Context |
|---|---|---|
| 1 | Dividend Yield | Ratio or percent |
| 2 | P/E | Multiple |
| 3 | P/S | Multiple |
| 4 | P/B | Multiple |
| 10 | EV/EBIT | Multiple |
| 11 | EV/EBITDA | Multiple |
| 19 | PEG | Multiple |
| 20 | Dividend Payout | Ratio or percent |
| 33 | ROE | Ratio or percent |
| 34 | ROA | Ratio or percent |
| 37 | ROIC | Ratio or percent |
| 39 | Equity Ratio | Ratio or percent |
| 40 | Debt to Equity | Multiple |
| 42 | Net Debt / EBITDA | Multiple |
| 44 | Current Ratio | Multiple |

### `Report` (Full Financial Statement)
Income statement: `Revenues`, `Gross_Income`, `Operating_Income`, `Profit_Before_Tax`, `Profit_To_Equity_Holders`, `Earnings_Per_Share`

Balance sheet: `Total_Assets`, `Total_Equity`, `Current_Assets`, `Non_Current_Assets`, `Cash_And_Equivalents`, `Financial_Assets`, `Intangible_Assets`, `Tangible_Assets`, `Current_Liabilities`, `Non_Current_Liabilities`, `Net_Debt`

Cash flow: `Cash_Flow_From_Operating_Activities`, `Cash_Flow_From_Investing_Activities`, `Cash_Flow_From_Financing_Activities`, `Free_Cash_Flow`

Metadata: `Year`, `Period`, `Report_Start_Date`, `Report_End_Date`, `Report_Date`, `Currency`, `Broken_Fiscal_Year`

Reports come in three variants: `ReportsYear` (annual), `ReportsQuarter` (quarterly), `ReportsR12` (rolling 12 months).

---

## Data Flow

```
UI (StockMarketForm)
  → UseCase.ExecuteUseCaseAsync(params)
    → IHttpRequestSender.ExecuteSender(SenderOptions, urlParams)
      → HttpRequestSender builds final URL
        → HttpClient.GetAsync(finalUrl)
          → HttpResponseMessage
    → JsonSerializer.Deserialize<T>(content) (System.Text.Json, case-insensitive)
  → Typed response model returned to caller
```

---

## Caching

- `GetMetadataUseCase` caches branches, sectors, markets, and stock splits **in memory** after first fetch. Subsequent calls return cached data.
- No other caching layer exists. Each instrument selection triggers fresh API calls for prices, KPIs, and reports.

---

## Known Quirks

1. **URL separator inconsistency:** Endpoints using `urlParams` that already include `?` use `&authKey=` (report calendar, dividend calendar, insiders). Others use `?authKey=`.
2. **HttpClient per request:** `HttpRequestSender` creates a new `HttpClient` instance for each call. This works but is not optimal for high-throughput scenarios.
3. **StockPriceList.D is a string:** Date is returned as a string, not `DateTime`. Callers must parse it (e.g., `DateTime.TryParse(p.D, out var d)`).
4. **KPI unit ambiguity:** The API does not consistently indicate whether percentage KPIs are returned as ratios (0.15) or percentages (15.0). The `NormalizeToRatioWithFlags` method handles this with per-KPI heuristics.

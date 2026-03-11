# Copilot Guidelines

Instructions for AI assistants working in this codebase.

---

## Language Conventions

- **Code** is written in English (class names, method names, variable names).
- **Code comments** must be written in **English**. Do not add comments in Swedish.
- **UI labels**, signal texts, and reasoning strings displayed to the user remain in **Swedish**.
- Do not translate existing Swedish UI strings to English or vice versa.

---

## Architecture Rules

1. **Core has zero infrastructure dependencies.** Never add NuGet packages to `Core` that require network, file system, or framework-specific features. The only allowed packages are domain/utility libraries (currently: iText7 for PDF generation). Note: `Newtonsoft.Json` is listed in `Core.csproj` as a transitive dependency of iText7 — it is **not directly used** in any source file.

2. **New API endpoints** must go through the existing pattern:
   - Add a value to `SenderOptions` enum
   - Add a case in `HttpRequestSender.ExecuteSender()` switch
   - Create or update a use case that calls `IHttpRequestSender`

3. **New analysis logic** belongs in `Core/Helpers/` as a **static class** with a clear entry method (`Build()`, `Evaluate()`, `Calculate()`, `Analyze()`).

4. **New use cases** implement an `I*UseCase` interface in `Core/Interfaces/` with `ExecuteUseCaseAsync()` pattern. Register in `Program.cs`.

5. **Never bypass DI.** All services are registered in `Program.cs`. Do not use `new` for services in `StockMarketForm` or other consumers.

6. **All model classes must live in `Core/Models/`.** Never define model or DTO classes inside helper files, use case files, or other non-model locations. Each model should have its own file following the `{Name}Model` naming convention.

7. **All enums must live in `Core/Enums/`.** Never define enums inside model files, helper files, or other locations. Each enum should have its own file. The only exception is enums inside `Core/Models/ResponseModel/` that are part of an API response DTO.

---

## Signal Logic — Critical Rule

**`SignalEngineHelper.Calculate()` is the single source of truth for all buy/sell signals.**

- UI and PDF all call this same method.
- Never add signal logic directly in StockMarketForm or PdfHtmlBuilder.
- If you need to change signal behavior, modify `SignalEngineHelper` and it will propagate everywhere.
- The `HasSignal` property must be `true` only for actual buy signals. `Watch`, `Hold`, `Neutral`, `Avoid` must have `HasSignal = false`.

---

## Unit Convention — Critical Rule

**All percentage KPI values are stored as RATIO internally.**

```
0.15 = 15%
0.035 = 3.5%
```

- Conversion to display percent happens **only** in UI rendering and PDF generation.
- Never double-normalize (dividing an already-normalized value by 100 again).
- The `NormalizeToRatioWithFlags()` method in `BorsdataFundamentalEngineHelper` handles API ambiguity.
- When comparing thresholds in scoring logic, use ratio format: `> 0.15m` means "> 15%".

---

## Naming Conventions

| Type | Pattern | Example |
|---|---|---|
| Use case interface | `I{Action}UseCase` | `IGetStockPricesUseCase` |
| Use case class | `{Action}UseCase` | `GetStockPriceUseCase` |
| Use case method | `ExecuteUseCaseAsync(params)` | — |
| Engine helper | `{Name}EngineHelper` (static) | `BorsdataTechnicalEngineHelper` |
| Engine entry method | `Build()`, `Evaluate()`, `Calculate()` | — |
| Domain model | `{Name}Model` | `FundamentalModel`, `TechnicalIndicatorsModel` |
| API response DTO | `Borsdata{Name}Response` | `BorsdataKpiResponse` |
| Enum | Descriptive name | `SenderOptions`, `SignalType`, `PositionAction` |

---

## Risk Profile

Only the **Conservative** profile is implemented. There is no `RiskProfile` enum — Conservative thresholds are hardcoded as constants in `SignalEngineHelper` (e.g., `CONSERVATIVE_TA_STRONG_THRESHOLD`, `CONSERVATIVE_RR_BLOCK_THRESHOLD`).

- Conservative uses **hysteresis** (different block/release thresholds) to prevent signal flicker near boundaries.
- All signal logic uses Conservative constants directly. There is no profile selection or branching.

---

## PDF Generation

- HTML is built in `PdfHtmlBuilder.Build()` (`Core/Helpers/PDFHtmlEngineHelper.cs`).
- The PDF is designed to be **fed to an AI assistant** for further analysis. It contains a prompt structure asking the AI to read all data, search for news, check timing, and give a final recommendation.
- Preserve the AI prompt structure when modifying PDF content.
- Converted to PDF via iText7 in `FileConversionUseCase`.

---

## UI Patterns

- `StockMarketForm` is the main form. `PositionInputForm` and `PositionResultForm` are dialog forms for the position advisor feature.
- Analysis results display in three `TableLayoutPanel` areas: `tableTA`, `tableFA`, `tableConclusion`.
- Charts use **ScottPlot** `FormsPlot` controls (added programmatically to tab pages).
- Grid styling is centralized in `StyleDataGridView()`.
- Buttons: `btnAnalysis` triggers analysis, `btnAddPdf` exports PDF. Both are disabled until data is loaded.

---

## WinForms — Form.cs and Designer.cs Structure

WinForms uses **partial classes** to separate UI structure from behavioral logic. `Form.Designer.cs` contains the designer-generated code and `Form.cs` contains behavior, event handlers, and logic. This separation is critical for Visual Studio Designer to function correctly and for the code to remain maintainable.

### Form Structure Rules

- **Never modify `InitializeComponent()` manually.** This method is generated by Visual Studio Designer and will be overwritten on designer changes.
- **Never place designer code in `Form.cs`.** Code that creates controls (`new Button()`, `new Label()`), sets layout properties (`Location`, `Size`, `Dock`, `Anchor`), or calls `Controls.Add()` belongs in `Form.Designer.cs`.
- **Permanent UI controls must be defined in `Form.Designer.cs`.** All controls that are part of the form's fixed layout must be declared, instantiated, and configured in the designer file.
- **`Form.cs` must only contain behavior and logic:**
  - Constructor logic after `InitializeComponent()`
  - Event handlers (e.g., `btnAnalysis_Click`)
  - Data initialization and data binding
  - UI update methods that change existing control content (text, color, visibility)
  - Calls to services, repositories, or use cases
- **Business logic must live outside the form.** Complex calculations, validation, and data access belong in `Core/Helpers/`, use cases, or separate service classes.

### What Copilot May and May Not Generate in Form.cs

**Allowed in `Form.cs`:**
- Event handlers that respond to user interactions
- Methods that update existing control properties (e.g., `.Text`, `.Visible`, `.Enabled`, `.BackColor`)
- Data binding and initialization of lists/grids with data
- Calls to injected services and use cases
- Simple validation logic tied to UI flow

**Forbidden in `Form.cs`:**
- `new Button()`, `new Label()`, `new TextBox()`, or other control instantiations for permanent UI elements
- `Controls.Add(...)` for permanent controls
- Assignment of `Location`, `Size`, `Dock`, `Anchor`, or other layout code
- Creation of layout panels (`TableLayoutPanel`, `FlowLayoutPanel`, `SplitContainer`)
- Direct modification of `InitializeComponent()`

---

## Reuse-First Principle — Critical Rule

**Never reinvent the wheel. Always analyze existing functions before writing new logic.**

Before implementing any new feature or modifying behavior, the AI assistant **must**:

1. **Search for existing helpers** in `Core/Helpers/` that already solve the problem or a similar one.
2. **Check existing model properties** — `FundamentalModel`, `TechnicalIndicatorsModel`, `SignalResult`, `PositionAnalysis` may already contain the data you need.
3. **Use centralized methods** instead of local recalculations:
   - Signal decisions → `SignalEngineHelper.Calculate()` (never recalculate in StockMarketForm, PDF, or other UI)
   - Combined score → `SignalEngineHelper.CalculateCombinedScore()` (never use custom formulas in UI)
   - Momentum Override → `SignalResult.IsMomentumOverride` (never duplicate the threshold checks locally)
   - FA Score → `BorsdataFundamentalEngineHelper.CalculateFAScore()` (never score fundamentals elsewhere)
   - Risk/Reward → `SignalResult.RiskRewardRatio`, `.SuggestedStop`, `.SuggestedTarget` (never recalculate)
   - ROIC display → `BorsdataFundamentalEngineHelper.FormatRoicForDisplay()` (never format manually)
4. **Extend existing helpers** rather than creating parallel logic. If `BorsdataTechnicalEngineHelper` computes MA40 and MA200, add new MA logic there — do not create a second MA calculator.
5. **Reuse constants** from `SignalEngineHelper` (e.g., `FA_STRONG_THRESHOLD`, `MOMENTUM_OVERRIDE_TA_MIN`) instead of hardcoding values.
6. **Check `SenderOptions` enum** before adding new API endpoints — the endpoint may already exist.
7. **Check metadata cache** in `IGetMetadataUseCase` before fetching branch/sector/market data again.

**Violation examples to avoid:**
- ❌ Recalculating `isMomentumOverride` in StockMarketForm with local threshold checks
- ❌ Using `(f.FAScore / 50.0 * 50) + (t.TAScore / 100.0 * 50)` instead of `CalculateCombinedScore()`
- ❌ Building a new "signal classifier" instead of calling `SignalEngineHelper.Calculate()`
- ❌ Creating a new `CalculateRSI()` method when `CalculateWildersRsi()` already exists in `BorsdataTechnicalEngineHelper`

**When in doubt:** Search the codebase with `get_symbols_by_name` or `code_search` before writing new logic. If a function with 80% of the needed behavior exists, **extend it** rather than creating a duplicate.

---

## Common Pitfalls

1. **Don't create HttpClient outside HttpRequestSender.** All HTTP calls go through `IHttpRequestSender`.
2. **Don't add NuGet packages to Core without strong justification.** Core should remain infrastructure-free.
3. **Don't modify `StockMarketForm.Designer.cs` manually** unless absolutely necessary — it's generated by the WinForms designer.
4. **Score ranges differ between FA and TA.** FA Score is 0–50, TA Score is 0–100. Combined score has its own formula in `SignalEngineHelper.CalculateCombinedScore()`.
5. **All JSON deserialization uses System.Text.Json** with `PropertyNameCaseInsensitive = true`. Newtonsoft.Json is not directly used in any source file (it exists only as a transitive dependency of iText7).
6. **`StockPriceList.D` is a string**, not DateTime. Always parse before comparing dates.

---

## Code Style Rules

1. **No orphan comments.** Do not leave comments referencing resolved tasks, ticket numbers, or fix labels (e.g., `// Fix 3: ...`, `// Prio 1.2`). Comments must describe **what the code does or why**, not its history. If a change is merged, the reference comment is dead weight — remove it.

2. **Use descriptive variable names.** Never use single-letter or cryptic variable names like `n`, `v`, `x`, `t2`, `r2`. Always use names that explain the purpose:
   - ❌ `int n = Math.Min(stockCloses.Count, indexCloses.Count);`
   - ✅ `int sampleCount = Math.Min(stockCloses.Count, indexCloses.Count);`
   - ❌ `decimal r2 = r12.Revenues.Value;`
   - ✅ `decimal latestRevenue = r12.Revenues.Value;`

3. **Method signatures must keep parameters on a single line.** Do not split parameters across multiple lines unless the code will not compile otherwise.
   ```csharp
   // ✅ Correct
   public static void CalculateRelativeStrength(TechnicalIndicatorsModel model, IReadOnlyList<decimal> stockCloses, IReadOnlyList<decimal> indexCloses, int lookback = 20)

   // ❌ Wrong — split across multiple lines
   public static void CalculateRelativeStrength(
       TechnicalIndicatorsModel model,
       IReadOnlyList<decimal> stockCloses,
       IReadOnlyList<decimal> indexCloses,
       int lookback = 20)
   ```



using Core.Models;

namespace Core.Helpers
{
    public static class KavastuEngineHelper
    {
        public static KavastuModel Evaluate(FundamentalModel f, TechnicalIndicatorsModel t, bool requireStrongFA = true)
        {
            if (requireStrongFA && f.FAScore < 25)
            {
                return new KavastuModel
                {
                    IsBuy = false,
                    Decision = "AVVAKTA",
                    Reason = $"FA för svag för Kavastu (FA {f.FAScore}/50, kräver ≥ 25)"
                };
            }

            // 2) Rule check (only TA primitives - NOT TAScore/TASignal)
            bool priceOk = t.PriceAboveMA40 && t.PriceAboveMA200;
            bool structureOk = t.MA40AboveMA200 && t.MA40TrendingUp;
            bool momentumOk = t.Momentum14 > 0m;
            bool rsiOk = t.Rsi14 >= 40m && t.Rsi14 <= 70m;
            bool confirmationOk = t.TwoDayTrendConfirmation;
            bool stageOk = t.Stage?.Contains("Stage 2") == true;

            // 3) Final decision
            bool isBuy = priceOk && structureOk && momentumOk && rsiOk && confirmationOk && stageOk;
            if (!isBuy)
            {
                var reasons = new List<string>();

                if (!priceOk) reasons.Add("Pris ej över MA40/MA200");
                if (!structureOk) reasons.Add("Trendstruktur svag (MA40≤MA200 eller MA40 lutar ej upp)");
                if (!momentumOk) reasons.Add("Momentum ej positivt");
                if (!rsiOk) reasons.Add($"RSI utanför 40–70 (RSI={t.Rsi14:0})");
                if (!confirmationOk) reasons.Add("Ingen 2-dagars bekräftelse över MA40");
                if (!stageOk) reasons.Add($"Fel stage ({t.Stage ?? "-"})");

                return new KavastuModel
                {
                    IsBuy = false,
                    Decision = "AVVAKTA",
                    Reason = string.Join(" | ", reasons)
                };
            }

            return new KavastuModel
            {
                IsBuy = true,
                Decision = "KÖP (Kavastu-regler)",
                Reason = "Pris över MA40/MA200 | MA40>MA200 + lutar upp | Momentum>0 | RSI 40–70 | 2-dagars bekräftelse | Stage 2"
            };
        }
    }
}

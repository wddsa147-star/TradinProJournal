using TradinProJournal.Models;

namespace TradinProJournal.Services
{
    public class AIService
    {

        // ==========================================
        // TRADE REVIEW GENERATOR
        // ==========================================


        public AIReview AnalyzeTrade(
            Trade trade)
        {

            var review =
                new AIReview();


            review.TradeId =
                trade.Id;


            review.UserId =
                trade.UserId;



            review.AIModel =
                "TradinPro AI Coach";



            review.IsReviewed =
                true;



            review.ReviewedDate =
                DateTime.UtcNow;



            review.CreatedAt =
                DateTime.UtcNow;



            review.UpdatedAt =
                DateTime.UtcNow;





            // Scores


            review.TradingScore =
                CalculateTradingScore(trade);



            review.RiskScore =
                CalculateRiskScore(trade);



            review.PsychologyScore =
                CalculatePsychologyScore(trade);



            review.StrategyScore =
                CalculateStrategyScore(trade);





            // Analysis


            review.MarketAnalysis =
                GenerateMarketAnalysis(trade);



            review.EntryAnalysis =
                GenerateEntryAnalysis(trade);



            review.ExitAnalysis =
                GenerateExitAnalysis(trade);



            review.RiskAnalysis =
                GenerateRiskAnalysis(trade);



            review.PsychologyAnalysis =
                GeneratePsychologyAnalysis(trade);



            return review;

        }





        // ==========================================
        // TRADING SCORE
        // ==========================================


        private int CalculateTradingScore(
            Trade trade)
        {

            int score = 50;



            if(trade.NetProfitLoss > 0)
            {
                score += 20;
            }
            else
            {
                score -= 10;
            }



            if(trade.RiskRewardRatio >= 2)
            {
                score += 20;
            }



            if(score > 100)
            {
                score = 100;
            }



            if(score < 0)
            {
                score = 0;
            }



            return score;

        }
        // ==========================================
        // RISK SCORE
        // ==========================================

        private int CalculateRiskScore(
            Trade trade)
        {

            int score = 50;



            // Good risk reward

            if(trade.RiskRewardRatio >= 2)
            {
                score += 25;
            }
            else if(trade.RiskRewardRatio < 1)
            {
                score -= 20;
            }





            // Risk percentage control

            if(trade.RiskPercent <= 2)
            {
                score += 15;
            }
            else if(trade.RiskPercent > 5)
            {
                score -= 25;
            }





            // Stop loss usage

            if(trade.StopLoss > 0)
            {
                score += 10;
            }



            return NormalizeScore(score);

        }





        // ==========================================
        // PSYCHOLOGY SCORE
        // ==========================================

        private int CalculatePsychologyScore(
            Trade trade)
        {

            int score = 60;



            if(!string.IsNullOrEmpty(
                trade.EmotionBefore))
            {
                score += 10;
            }



            if(!string.IsNullOrEmpty(
                trade.EmotionAfter))
            {
                score += 10;
            }



            if(trade.StressLevel <= 3)
            {
                score += 15;
            }
            else if(trade.StressLevel >= 8)
            {
                score -= 20;
            }



            return NormalizeScore(score);

        }





        // ==========================================
        // STRATEGY SCORE
        // ==========================================

        private int CalculateStrategyScore(
            Trade trade)
        {

            int score = 50;



            if(!string.IsNullOrEmpty(
                trade.Strategy))
            {
                score += 20;
            }



            if(!string.IsNullOrEmpty(
                trade.Setup))
            {
                score += 15;
            }



            if(!string.IsNullOrEmpty(
                trade.EntryReason))
            {
                score += 15;
            }



            return NormalizeScore(score);

        }





        // ==========================================
        // SCORE LIMITER
        // ==========================================

        private int NormalizeScore(
            int score)
        {

            if(score > 100)
            {
                return 100;
            }



            if(score < 0)
            {
                return 0;
            }



            return score;

        }
        // ==========================================
        // MARKET ANALYSIS
        // ==========================================

        private string GenerateMarketAnalysis(
            Trade trade)
        {

            string analysis = "";



            if(!string.IsNullOrEmpty(
                trade.Trend))
            {

                analysis +=
                    $"Market trend detected: {trade.Trend}. ";

            }
            else
            {

                analysis +=
                    "Market trend information is missing. ";

            }




            if(!string.IsNullOrEmpty(
                trade.Volatility))
            {

                analysis +=
                    $"Volatility condition: {trade.Volatility}. ";

            }



            if(!string.IsNullOrEmpty(
                trade.NewsImpact))
            {

                analysis +=
                    $"News impact considered: {trade.NewsImpact}. ";

            }



            return analysis;

        }





        // ==========================================
        // ENTRY ANALYSIS
        // ==========================================

        private string GenerateEntryAnalysis(
            Trade trade)
        {

            if(string.IsNullOrEmpty(
                trade.EntryReason))
            {

                return
                "Entry reason was not recorded. Improve trade planning before entering.";

            }



            return
            "Entry decision recorded correctly. " +
            "Continue documenting the reason behind every entry.";

        }





        // ==========================================
        // EXIT ANALYSIS
        // ==========================================

        private string GenerateExitAnalysis(
            Trade trade)
        {

            if(trade.NetProfitLoss > 0)
            {

                return
                "Profitable exit. Review whether the maximum move was captured.";

            }



            if(trade.NetProfitLoss < 0)
            {

                return
                "Loss trade. Review exit timing and stop-loss management.";

            }



            return
            "Break-even trade. Analyze risk management.";

        }





        // ==========================================
        // RISK ANALYSIS
        // ==========================================

        private string GenerateRiskAnalysis(
            Trade trade)
        {

            if(trade.RiskPercent > 5)
            {

                return
                "Risk level is high. Consider reducing position size.";

            }



            if(trade.RiskRewardRatio < 1)
            {

                return
                "Risk reward ratio is below recommended level.";

            }



            return
            "Risk management looks acceptable.";

        }





        // ==========================================
        // PSYCHOLOGY ANALYSIS
        // ==========================================

        private string GeneratePsychologyAnalysis(
            Trade trade)
        {

            if(trade.StressLevel >= 8)
            {

                return
                "High stress detected. Focus on emotional control.";

            }



            if(string.IsNullOrEmpty(
                trade.EmotionBefore))
            {

                return
                "Record emotions before trading to improve self awareness.";

            }



            return
            "Psychology tracking is improving. Continue journaling emotions.";

        }
        // ==========================================
        // MISTAKE DETECTION
        // ==========================================

        public string DetectMistakes(
            Trade trade)
        {

            List<string> mistakes =
                new();



            if(trade.RiskPercent > 5)
            {
                mistakes.Add(
                    "Risk percentage is too high");
            }



            if(trade.RiskRewardRatio < 1)
            {
                mistakes.Add(
                    "Poor risk reward ratio");
            }



            if(string.IsNullOrEmpty(
                trade.EntryReason))
            {
                mistakes.Add(
                    "Entry reason not documented");
            }



            if(trade.StressLevel >= 8)
            {
                mistakes.Add(
                    "Emotional pressure detected");
            }



            if(!mistakes.Any())
            {
                return
                "No major mistakes detected.";
            }



            return string.Join(
                ", ",
                mistakes);

        }





        // ==========================================
        // IMPROVEMENT SUGGESTIONS
        // ==========================================

        public string GenerateSuggestions(
            Trade trade)
        {

            List<string> suggestions =
                new();



            if(trade.RiskPercent > 2)
            {
                suggestions.Add(
                    "Reduce risk per trade.");
            }



            if(trade.RiskRewardRatio < 2)
            {
                suggestions.Add(
                    "Look for higher reward setups.");
            }



            if(string.IsNullOrEmpty(
                trade.LessonsLearned))
            {
                suggestions.Add(
                    "Write lessons after every trade.");
            }



            if(!suggestions.Any())
            {
                return
                "Keep following your current trading process.";
            }



            return string.Join(
                Environment.NewLine,
                suggestions);

        }





        // ==========================================
        // TRADING ACTION PLAN
        // ==========================================

        public string CreateActionPlan(
            Trade trade)
        {

            return
            "1. Review entry quality." +
            "\n2. Check risk management." +
            "\n3. Control emotions." +
            "\n4. Improve trade documentation.";

        }





        // ==========================================
        // FINAL SERVICE CLOSE
        // ==========================================

    }
}
namespace Zayyen.Core.Helping
{
    public static class ColorMatcher
    {
        private static (double H, double S, double L)? ToHsl(string? hex)
        {
            if (string.IsNullOrWhiteSpace(hex)) return null;
            hex = hex.Trim().TrimStart('#');
            if (hex.Length != 6) return null;
            double r, g, b;
            try
            {
                r = Convert.ToInt32(hex.Substring(0, 2), 16) / 255.0;
                g = Convert.ToInt32(hex.Substring(2, 2), 16) / 255.0;
                b = Convert.ToInt32(hex.Substring(4, 2), 16) / 255.0;
            }
            catch (FormatException)
            {
                return null;
            }
            double max = Math.Max(r, Math.Max(g, b));
            double min = Math.Min(r, Math.Min(g, b));
            double l = (max + min) / 2, h = 0, s = 0;
            if (max != min)
            {
                double d = max - min;
                s = l > 0.5 ? d / (2 - max - min) : d / (max + min);
                if (max == r) h = (g - b) / d + (g < b ? 6 : 0);
                else if (max == g) h = (b - r) / d + 2;
                else h = (r - g) / d + 4;
                h *= 60;
            }
            return (h, s, l);
        }
        //محايد:باهتاللون،أوغامقجداً،أوفاتحجداً(عدّليالعتباتحسبتجربتك)
        private static bool IsNeutral((double H, double S, double L) c) =>
        c.S < 0.18 || c.L < 0.15 || c.L > 0.90;
        //أسودتقريباً
        private static bool IsBlackish((double H, double S, double L) c) => c.L < 0.15;
        //بني:درجةبرتقالية/ترابية،غامقةإلىمتوسطة
        private static bool IsBrownish((double H, double S, double L) c) =>
        c.H >= 10 && c.H <= 50 && c.S >= 0.2 && c.L >= 0.10 && c.L < 0.55;
        //ألوانترابية:بيج،كريمي،جملي،تان،بني
        private static bool IsEarth((double H, double S, double L) c) =>
        c.H >= 15 && c.H <= 60 && c.S >= 0.10 && c.L >= 0.15 && c.L <= 0.95;
        //3=ممتاز،2=جيد،1=مجهول،0=تعارض
        public static int Score(string? hexA, string? hexB)
        {
            var a = ToHsl(hexA);
            var b = ToHsl(hexB);
            if (a is null || b is null) return 1;
            if (IsNeutral(a.Value) || IsNeutral(b.Value)) return 3;
            double diff = Math.Abs(a.Value.H - b.Value.H);
            if (diff > 180) diff = 360 - diff;
            if (diff <= 25) return 3;
            //نفسالدرجةتقريباً
            if (diff <= 60) return 2;
            //متجاورة
            if (diff >= 150) return 2;
            //متقابلة
            return 0;
            //تعارض
        }
        //نفسScoreبسبدرجةأدق:
        //-أسودمعبني=تعارض(الصفر)
        //-ألوانترابيةمعبعض(بيجمعبني...)=تناغم،بونص
        //-محايدمعمحايد:الأقرببالفتح/الغمقأفضل(أبيضمعأبيض)
        //البونصدايماًأقلمن1،فبتبقىالمستوياتالأساسيةمتلماهي.
        public static double ScoreFine(string? hexA, string? hexB)
        {
            var a = ToHsl(hexA);
            var b = ToHsl(hexB);
            if (a is null || b is null) return 1;
            var ca = a.Value;
            var cb = b.Value;
            //تعارضكلاسيكي:أسودمعبني
            if ((IsBlackish(ca) && IsBrownish(cb)) || (IsBrownish(ca) && IsBlackish(cb)))
                return 0;
            double score = Score(hexA, hexB);
            double bonus = 0;
            if (IsNeutral(ca) && IsNeutral(cb))
                bonus += 0.9 * (1 - Math.Abs(ca.L - cb.L));
            if (IsEarth(ca) && IsEarth(cb))
                bonus += 0.6;
            return score + Math.Min(bonus, 0.99);
        }
        //تقييملونمرشّحمقابلعدةألوانمرجعية(القطعةالأساسية+باقيقطعالإطلالة).
        //بيرجّعالمتوسط،فالقطعةلازمتناسبالكلموبسالقطعةالأساسية.
        public static double ScoreOutfit(string? candidateHex, IEnumerable<string?> referenceHexes)
        {
            var scores = referenceHexes
            .Where(r => !string.IsNullOrWhiteSpace(r))
            .Select(r => ScoreFine(r, candidateHex))
            .ToList();
            return scores.Count == 0 ? 1 : scores.Average();
        }
    }
}

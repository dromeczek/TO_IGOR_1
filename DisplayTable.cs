using System.Globalization;
using System.Text.RegularExpressions;

namespace TO_IGOR
{
    public sealed class DisplayTable : ConsoleInterface
    {
        private readonly ExchangeApp _app;
        public DisplayTable(ExchangeApp app) => _app = app;

        protected override bool checkCondition(string cond)
            => cond.Equals("show", StringComparison.OrdinalIgnoreCase)
               || cond.StartsWith("exchange", StringComparison.OrdinalIgnoreCase);

        protected override void handleCondition(string param)
        {
            if (param.Equals("show", StringComparison.OrdinalIgnoreCase))
            {
                var (id, dt) = _app.Meta();
                Console.WriteLine($"Tabela: {id}, data: {dt:yyyy-MM-dd}");
                foreach (var r in _app.AllRates().OrderBy(r => r.id))
                    Console.WriteLine($"{r.id,-5} {r.name,-24} mid={r.rate,8:F4} mult={r.mult,3} (PLN/1={r.PlnPerUnit:F6})");
                return;
            }

            var m = Regex.Match(param, @"^exchange\s+([A-Za-z]{3})\s+([A-Za-z]{3})\s+([0-9]+(?:[.,][0-9]+)?)\s*$",
                                RegexOptions.IgnoreCase);
            if (!m.Success)
            {
                Console.WriteLine("Użycie: exchange <FROM> <TO> <AMOUNT> (np. exchange eur pln 100,50)");
                return;
            }

            var from = m.Groups[1].Value;
            var to   = m.Groups[2].Value;
            var rawAmount = m.Groups[3].Value.Replace(',', '.');

            if (!double.TryParse(rawAmount, NumberStyles.Float, CultureInfo.InvariantCulture, out var amount))
            {
                Console.WriteLine("Błędna kwota (użyj kropki lub przecinka).");
                return;
            }

            if (!_app.TryConvertVerbose(from, to, amount, out var converted, out var msg))
            {
                Console.WriteLine(msg);
                return;
            }

            Console.WriteLine(msg);
            Console.WriteLine($"{amount.ToString("F2", CultureInfo.InvariantCulture)} {from.ToUpper()} = " +
                              $"{converted.ToString("F2", CultureInfo.InvariantCulture)} {to.ToUpper()}");
        }
    }
}

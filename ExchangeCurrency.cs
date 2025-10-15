using System.Globalization;
using System.Text.RegularExpressions;

namespace TO_IGOR
{
    public sealed class ExchangeCurrency : ConsoleInterface
    {
        private readonly ExchangeApp _app;

        public ExchangeCurrency(ExchangeApp app)
        {
            _app = app;
            this.setNext(new Exit()); // koniec łańcucha
        }

        protected override bool checkCondition(string cond) =>
            cond.StartsWith("exchange", StringComparison.OrdinalIgnoreCase);

        protected override void handleCondition(string param)
        {
            var m = Regex.Match(param,
                @"^exchange\s+([A-Za-z]{3})\s+([A-Za-z]{3})\s+([0-9]+(?:[.,][0-9]+)?)\s*$",
                RegexOptions.IgnoreCase);

            if (!m.Success)
            {
                Console.WriteLine("Użycie: exchange <FROM> <TO> <AMOUNT> (np. exchange EUR PLN 100,50)");
                return;
            }

            string from = m.Groups[1].Value.ToUpperInvariant();
            string to   = m.Groups[2].Value.ToUpperInvariant();
            string raw  = m.Groups[3].Value.Replace(',', '.');

            if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out double amount))
            {
                Console.WriteLine("Niepoprawna kwota.");
                return;
            }

            if (!_app.TryConvertVerbose(from, to, amount, out var converted, out var msg))
            {
                Console.WriteLine(msg);
                return;
            }

            Console.WriteLine(msg);
            Console.WriteLine($"{amount:F2} {from} = {converted:F2} {to}");
        }
    }
}
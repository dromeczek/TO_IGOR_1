namespace TO_IGOR
{
    public sealed class ExchangeApp
    {
        private readonly ExchangeTable _table;
        private readonly Exchange _exchange = new();

        public ExchangeApp(ExchangeTable table) => _table = table;

        public bool TryRate(string from, string to, out double rate)
        {
            rate = 0;
            if (!_table.TryGet(from, out var rFrom)) return false;
            if (!_table.TryGet(to, out var rTo))     return false;
            rate = rFrom.PlnPerUnit / rTo.PlnPerUnit;
            return !(double.IsNaN(rate) || double.IsInfinity(rate) || rate <= 0);
        }

        // nowa metoda do komunikatów
        public bool TryConvertVerbose(string from, string to, double amount, out double result, out string message)
        {
            result = 0;
            from = from.ToUpperInvariant();
            to   = to.ToUpperInvariant();

            if (amount < 0) { message = "Kwota nie może być ujemna."; return false; }
            if (amount > 1e12) { message = "Kwota zbyt duża."; return false; }

            if (!_table.TryGet(from, out var rFrom)) { message = $"Nieznany kod waluty: {from}."; return false; }
            if (!_table.TryGet(to, out var rTo))     { message = $"Nieznany kod waluty: {to}.";   return false; }

            var rate = rFrom.PlnPerUnit / rTo.PlnPerUnit;
            if (rate <= 0 || double.IsNaN(rate) || double.IsInfinity(rate))
            { message = "Nieprawidłowy kurs przeliczeniowy."; return false; }

            result = _exchange.exchange(rate, amount);
            if (double.IsNaN(result) || double.IsInfinity(result))
            { message = "Wynik poza zakresem liczb."; return false; }

            message = $"Użyty kurs {from}/{to} = {rate:F6} (PLN/{from}={rFrom.PlnPerUnit:F6}, PLN/{to}={rTo.PlnPerUnit:F6}).";
            return true;
        }

        public (string TableId, DateTime PublishedAt) Meta() => (_table.id, _table.timestamp);
        public IEnumerable<ExchangeRate> AllRates() => _table.All();
        public double Convert(string from, string to, double amount)
        {
            if (!TryRate(from, to, out var rt)) throw new InvalidOperationException("Kurs niedostępny.");
            return _exchange.exchange(rt, amount);
        }
    }
}

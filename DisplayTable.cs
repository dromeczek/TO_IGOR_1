using System.Globalization;
using System.Text.RegularExpressions;

namespace TO_IGOR
{
    public sealed class DisplayTable : ConsoleInterface
    {
        private readonly ExchangeApp _app;

        public DisplayTable(ExchangeApp app)
        {
            _app = app;
            var exchange = new ExchangeCurrency(_app);
            this.setNext(exchange);
        }

        protected override bool checkCondition(string cond) =>
            cond.Equals("show", StringComparison.OrdinalIgnoreCase);

        protected override void handleCondition(string param)
        {
            var (id, dt) = _app.Meta();
            Console.WriteLine($"Tabela: {id}, data: {dt:yyyy-MM-dd}");
            foreach (var r in _app.AllRates().OrderBy(r => r.id))
                Console.WriteLine($"{r.id,-5} {r.name,-24} mid={r.rate,8:F4} mult={r.mult,3} (PLN/1={r.PlnPerUnit:F6})");
        }
    }
}
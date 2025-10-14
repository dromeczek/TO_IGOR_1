namespace TO_IGOR
{
    public sealed class ExchangeRate
    {
        public double rate { get; }     // kurs_sredni
        public double mult { get; }     // przelicznik (int w XML, tu double dla zgodności UML)
        public string id { get; }       // kod_waluty (ISO 4217)
        public string name { get; }     // nazwa_waluty

        // pomocnicze: PLN za 1 jednostkę tej waluty
        public double PlnPerUnit => rate / mult;

        public ExchangeRate(double rate, double mult, string id, string name)
        {
            this.rate = rate;
            this.mult = mult;
            this.id = id;
            this.name = name;
        }

        public bool equals(ExchangeRate r2) => string.Equals(this.id, r2.id, System.StringComparison.Ordinal);
    }
}
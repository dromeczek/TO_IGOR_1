namespace TO_IGOR
{
    public sealed class ExchangeTable
    {
        public string id { get; }           // numer_tabeli
        public DateTime timestamp { get; }  // data_publikacji
        private readonly Dictionary<string, ExchangeRate> _map;

        public ExchangeTable(string id, DateTime timestamp, IEnumerable<ExchangeRate> rates)
        {
            this.id = id;
            this.timestamp = timestamp;
            _map = rates.ToDictionary(r => r.id, r => r, StringComparer.Ordinal);
        }

        public bool TryGet(string code, out ExchangeRate rate) => _map.TryGetValue(code, out rate);
        public IReadOnlyCollection<ExchangeRate> All() => _map.Values;
    }
}
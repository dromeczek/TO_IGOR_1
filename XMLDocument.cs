using System.Globalization;
using System.Xml.Linq;

namespace TO_IGOR
{
    public sealed class XMLDocument : Document
    {
        private readonly string _xml;

        public XMLDocument(string xml) => _xml = xml;

        public ExchangeTable getTable()
        {
            var xdoc = XDocument.Parse(_xml);

            string id = xdoc.Root!.Element("numer_tabeli")!.Value.Trim();
            var ts = DateTime.Parse(xdoc.Root!.Element("data_publikacji")!.Value.Trim(),
                CultureInfo.InvariantCulture);

            var rates = new List<ExchangeRate>();
            foreach (var e in xdoc.Root!.Elements("pozycja"))
            {
                string code = e.Element("kod_waluty")!.Value.Trim();
                string name = e.Element("nazwa_waluty")!.Value.Trim();
                // "4,1234" -> "4.1234"
                string midRaw = e.Element("kurs_sredni")!.Value.Replace(",", ".");
                double mid = double.Parse(midRaw, CultureInfo.InvariantCulture);
                int mult = int.Parse(e.Element("przelicznik")!.Value.Trim(), CultureInfo.InvariantCulture);

                rates.Add(new ExchangeRate(mid, mult, code, name));
            }

            // PLN nie występuje w tabeli — dopinamy
            rates.Add(new ExchangeRate(1.0, 1, "PLN", "złoty polski"));

            return new ExchangeTable(id, ts, rates);
        }
    }
}
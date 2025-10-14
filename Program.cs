using System.Text;

namespace TO_IGOR
{
    internal class Program
    {
        static void Main()
        {
            // ISO-8859-2 (Latin-2) dla polskich znaków
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            // 1) Repo -> bajty
            IRemoteRepository repo = new Rest();
            var bytes = repo.get("https://static.nbp.pl/dane/kursy/xml/LastA.xml");

            // 2) Encoder -> tekst
            Encoder encoder = new ISOEncoder();
            string xml = encoder.encode(bytes);

            // 3) Document -> ExchangeTable
            Document doc = new XMLDocument(xml);
            var table = doc.getTable();

            // 4) App + UI (łańcuch)
            var app = new ExchangeApp(table);

            var menu = new Menu(app);
            var show = new DisplayTable(app);
            var exchange = new ExchangeCurrency(app);
            var exit = new Exit();

// ustaw kolejność obsługi poleceń
            menu.setNext(show).setNext(exchange).setNext(exit);

            Console.WriteLine("Polecenia: menu | show | exchange <FROM> <TO> <AMOUNT> | exit");
            while (true)
            {
                Console.Write("> ");
                var cmd = Console.ReadLine() ?? "";
                menu.handle(cmd);
            }
        }
    }
}
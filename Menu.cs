namespace TO_IGOR
{
    public sealed class Menu : ConsoleInterface
    {
        private readonly ExchangeApp _app;

        // Tworzy dalsze ogniwa: DisplayTable -> ExchangeCurrency -> Exit
        public Menu(ExchangeApp app)
        {
            _app = app;
            var show     = new DisplayTable(_app);     // w środku utworzy ExchangeCurrency
            this.setNext(show);                        // dalej samo poleci po łańcuchu
        }

        protected override bool checkCondition(string cond) =>
            cond.Equals("menu", StringComparison.OrdinalIgnoreCase);

        protected override void handleCondition(string param)
        {
            Console.WriteLine("Polecenia:");
            Console.WriteLine("  menu");
            Console.WriteLine("  show");
            Console.WriteLine("  exchange <FROM> <TO> <AMOUNT>");
            Console.WriteLine("  exit");
        }
    }
}
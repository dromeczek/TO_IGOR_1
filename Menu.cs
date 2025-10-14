namespace TO_IGOR
{
    public sealed class Menu : ConsoleInterface
    {
        private readonly ExchangeApp _app;
        public Menu(ExchangeApp app) => _app = app;

        protected override bool checkCondition(string cond) => cond.Equals("menu", StringComparison.OrdinalIgnoreCase);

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
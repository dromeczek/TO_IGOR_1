namespace TO_IGOR
{
    public sealed class Exit : ConsoleInterface
    {
        protected override bool checkCondition(string cond) => cond.Equals("exit", StringComparison.OrdinalIgnoreCase);

        protected override void handleCondition(string param)
        {
            Console.WriteLine("Do zobaczenia!");
            Environment.Exit(0);
        }
    }
}
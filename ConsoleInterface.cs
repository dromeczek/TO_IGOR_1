namespace TO_IGOR
{
    public abstract class ConsoleInterface
    {
        protected string parameter = string.Empty;
        protected ConsoleInterface? next;

        public void handle(string input)
        {
            parameter = input.Trim();
            if (!string.IsNullOrEmpty(parameter) && checkCondition(parameter))
            {
                handleCondition(parameter);
                return;
            }
            if (next != null) next.handle(input);
        }

        public ConsoleInterface setNext(ConsoleInterface n) { next = n; return n; }

        protected abstract bool checkCondition(string cond);
        protected abstract void handleCondition(string param);
    }
}
namespace TourBooking.Helpers
{
    public static class ConsoleHelper
    {
        private const string SuccessIcon = "✅";
        private const string ErrorIcon = "❌";
        private const string WarningIcon = "⚠️";
        private const string InfoIcon = "ℹ️";

        public static void Success(string message)
        {
            Write($"{SuccessIcon} {message}", ConsoleColor.Green);
        }

        public static void Error(string message)
        {
            Write($"{ErrorIcon} {message}", ConsoleColor.Red);
        }

        public static void Warning(string message)
        {
            Write($"{WarningIcon} {message}", ConsoleColor.Yellow);
        }

        public static void Info(string message)
        {
            Write($"{InfoIcon} {message}", ConsoleColor.Cyan);
        }

        public static void Title(string title)
        {
            Console.WriteLine();
            Write($"===== {title} =====", ConsoleColor.DarkCyan);
        }

        private static void Write(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }
    }
}

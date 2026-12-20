using System.Runtime.InteropServices;

namespace TourBooking.Helpers
{
    public static class Logo
    {
        private const string Title = "ce-ce tour";
        private const string Slogan = "Səyahətiniz bizimlə başlayır";
        private const string Heart = "🤍";
        private const string Wheel = "(o)";
        private const int Frames = 20;
        private const int FrameDelay = 45;

        private const string SoftPink = "\u001b[38;2;255;175;200m";
        private const string ResetColor = "\u001b[0m";

        private static bool _useSoftPink;

        public static void Show()
        {
            string[] bus = BuildBus();
            Console.WriteLine();

            if (Console.IsOutputRedirected)
            {
                DrawBus(bus, 0);
                DrawRoad(40);
                DrawSlogan(40);
                return;
            }

            _useSoftPink = TryEnableColorCodes();

            try
            {
                int width = Console.WindowWidth - 1;
                int busWidth = bus.Max(line => line.Length);
                int centerOffset = (width - busWidth) / 2;
                int top = Console.CursorTop;

                if (centerOffset < 0 || top + 9 >= Console.BufferHeight)
                {
                    DrawBus(bus, 0);
                    return;
                }

                Console.CursorVisible = false;
                for (int frame = 0; frame <= Frames; frame++)
                {
                    Console.SetCursorPosition(0, top);
                    DrawBus(bus, centerOffset * frame / Frames);
                    DrawRoad(width);
                    Thread.Sleep(FrameDelay);
                }

                DrawSlogan(width);
            }
            catch (IOException)
            {
                DrawBus(bus, 0);
            }
            finally
            {
                Console.CursorVisible = true;
            }
        }

        private static string[] BuildBus()
        {
            int textPadding = (22 - Title.Length) / 2;

            return new string[]
            {
                "  " + new string('_', 20),
                @" |  ___   ___   ___   |\",
                @" | |___| |___| |___|  | \",
                " |" + new string(' ', textPadding) + Title + new string(' ', 22 - textPadding - Title.Length) + "|",
                " |" + new string('_', 22) + "|",
                "    " + Wheel + new string(' ', 11) + Wheel
            };
        }

        private static void DrawBus(string[] bus, int offset)
        {
            foreach (string line in bus)
            {
                Console.Write(new string(' ', offset));

                int titleIndex = line.IndexOf(Title);
                if (titleIndex >= 0)
                {
                    WritePink(line.Substring(0, titleIndex));
                    WriteWhite(Title);
                    WritePink(line.Substring(titleIndex + Title.Length));
                }
                else
                {
                    WritePink(line);
                }

                Console.WriteLine();
            }
        }

        private static void WritePink(string text)
        {
            if (_useSoftPink)
            {
                Console.Write(SoftPink + text + ResetColor);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.Write(text);
                Console.ResetColor();
            }
        }

        private static void WriteWhite(string text)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(text);
            Console.ResetColor();
        }

        private static void DrawRoad(int width)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string('─', width));
            Console.ResetColor();
        }

        private static void DrawSlogan(int width)
        {
            string fullText = $"{Heart} {Slogan} {Heart}";
            int offset = Math.Max(0, (width - fullText.Length) / 2);

            Console.WriteLine();
            Console.Write(new string(' ', offset));
            WriteWhite(Heart + " ");
            WritePink(Slogan);
            WriteWhite(" " + Heart);
            Console.WriteLine();
        }

        private static bool TryEnableColorCodes()
        {
            const int StdOutputHandle = -11;
            const uint EnableVirtualTerminalProcessing = 0x0004;

            IntPtr handle = GetStdHandle(StdOutputHandle);
            if (!GetConsoleMode(handle, out uint mode))
                return false;

            return SetConsoleMode(handle, mode | EnableVirtualTerminalProcessing);
        }

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetStdHandle(int handle);

        [DllImport("kernel32.dll")]
        private static extern bool GetConsoleMode(IntPtr handle, out uint mode);

        [DllImport("kernel32.dll")]
        private static extern bool SetConsoleMode(IntPtr handle, uint mode);
    }
}

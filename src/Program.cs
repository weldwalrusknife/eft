using System;
using System.Diagnostics;
using System.Threading;

namespace EscapeFromTarkovCheat.Loader;

internal static class Program
{
    private const string Build = "2.7.0";

    private static int Main(string[] args)
    {
        Console.Title = $"{Build} — attach helper";
        Console.WriteLine($"build {Build}");

        if (args.Length > 0 && args[0] == "--probe")
        {
            Console.WriteLine(Attach.Probe() ? "process found" : "process not running");
            return 0;
        }

        for (var i = 0; i < 60; i++)
        {
            if (Attach.Probe())
            {
                Console.WriteLine("attached");
                Attach.Hold();
                return 0;
            }
            Thread.Sleep(1000);
        }

        Console.WriteLine("process was never found — start the game, then rerun with --probe");
        return 1;
    }
}

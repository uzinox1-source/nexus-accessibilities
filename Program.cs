using NexusTpeRunner;

if (!OperatingSystem.IsWindows())
{
    Console.WriteLine("Nexus Accessibility: native input is available only on Windows.");
    Console.WriteLine("The PWA is available separately in the web folder.");
    return;
}

if (args.Length == 0 || args.Contains("--help") || args.Contains("-h"))
{
    Console.WriteLine("Nexus Accessibility");
    Console.WriteLine("Commands:");
    Console.WriteLine("  status");
    Console.WriteLine("  send-key <key>");
    Console.WriteLine("  send-text <text>");
    Console.WriteLine("  move-cursor <dx> <dy>");
    Console.WriteLine("  click [left|right|double]");
    Console.WriteLine("  wheel <up|down> [ticks]");
    return;
}

switch (args[0].ToLowerInvariant())
{
    case "status":
        Console.WriteLine($"Windows: {OperatingSystem.IsWindows()}");
        Console.WriteLine($"Screen: {NativeInput.ScreenWidth}x{NativeInput.ScreenHeight}");
        if (NativeInput.GetCursorPos(out var point))
            Console.WriteLine($"Cursor: {point.X},{point.Y}");
        break;

    case "send-key":
        if (args.Length < 2) { Invalid("A key name is required."); return; }
        var vk = NativeInput.ResolveVk(args[1]);
        if (vk == 0) { Invalid($"Unknown key: {args[1]}"); return; }
        NativeInput.SendVk(vk, false);
        NativeInput.SendVk(vk, true);
        break;

    case "send-text":
        if (args.Length < 2) { Invalid("Text is required."); return; }
        foreach (char ch in string.Join(" ", args.Skip(1)))
        {
            NativeInput.SendUnicode(ch, false);
            NativeInput.SendUnicode(ch, true);
        }
        break;

    case "move-cursor":
        if (args.Length < 3 || !int.TryParse(args[1], out var dx) || !int.TryParse(args[2], out var dy))
            { Invalid("Usage: move-cursor <dx> <dy>"); return; }
        NativeInput.SendMoveRelative(dx, dy);
        break;

    case "click":
        NativeInput.EmitClick(args.Length > 1 ? args[1] : "Left");
        break;

    case "wheel":
        if (args.Length < 2) { Invalid("Usage: wheel <up|down> [ticks]"); return; }
        var ticks = args.Length > 2 && int.TryParse(args[2], out var parsed) ? parsed : 1;
        NativeInput.SendWheel(args[1].Equals("down", StringComparison.OrdinalIgnoreCase) ? "WheelDown" : "WheelUp", ticks);
        break;

    default:
        Invalid($"Unknown command: {args[0]}");
        break;
}

static void Invalid(string message)
{
    Console.Error.WriteLine(message);
    Environment.ExitCode = 1;
}

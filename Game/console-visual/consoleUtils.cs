namespace DisplayUtils;

public static class ConsoleUtils
{
    public static void writeLoc(char character, (ConsoleColor background, ConsoleColor foreground) colors, (int x,int y) pos)
    {
        Console.SetCursorPosition(pos.x,pos.y);
        Console.BackgroundColor = colors.background;
        Console.ForegroundColor = colors.foreground;
        Console.Write(character);
        Console.BackgroundColor = Display.colors["default"].backgroundColor;
        Console.ForegroundColor = Display.colors["default"].foregroundColor;
    }
}
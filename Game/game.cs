using DisplayUtils;
using Entities;

namespace ConsoleTower;

public class Game
{
    private Display? display;
    public void run()
    {
        initUI();
        startGame();
    }
    private void startGame()
    {
        var (width, height) = getScreenScale();
        var player = new Player((5, 5), (width - 1, height - 1));
        var floor = Display.colors["default"];

        var (visual, pos) = player.move();
        ConsoleUtils.writeLoc(visual[0, 0], floor, pos);

        while (true)
        {
            var key = Console.ReadKey(intercept: true).Key;
            if (key == ConsoleKey.Escape) break;

            player.sendInput(key);
            ConsoleUtils.writeLoc(' ', floor, pos);
            (visual, pos) = player.move();
            ConsoleUtils.writeLoc(visual[0, 0], floor, pos);
        }

        Console.ResetColor();
        Console.CursorVisible = true;
        Console.Clear();
    }
    private void initUI()
    {
        display = new Display(getScreenScale());
        display.initUI();
        display.drawUI();
    }

    private (int, int) getScreenScale()
    {
        return (Console.WindowWidth - 1, Console.WindowHeight - 1);
    }
}
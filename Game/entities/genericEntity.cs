using DisplayUtils;

namespace Entities;

public abstract class GenericEntity
{
    protected (int x, int y) position;
    protected (char,(ConsoleColor background, ConsoleColor foreground))[,] visual = new (char,(ConsoleColor background, ConsoleColor foreground))[1,1] {{('#',Display.colors["default"])}};

    public abstract ((char,(ConsoleColor background, ConsoleColor foreground))[,] visual, (int x, int y) position) move();

    public void changeVisual((char,(ConsoleColor background, ConsoleColor foreground))[,] visual)
    {
        this.visual = visual;
    }

}
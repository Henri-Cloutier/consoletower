namespace Entities;

public class Player : GenericEntity
{
    private (int x, int y) direction;
    private readonly (int x, int y) max;

    public Player((int x, int y) start, (int x, int y) max)
    {
        position = start;
        this.max = max;
        visual = new char[1,1] {{'@'}};
    }

    public void sendInput(ConsoleKey key)
    {
        direction = key switch
        {
            ConsoleKey.UpArrow    => (0, -1),
            ConsoleKey.DownArrow  => (0, 1),
            ConsoleKey.LeftArrow  => (-1, 0),
            ConsoleKey.RightArrow => (1, 0),
            _ => (0, 0)
        };
    }

    public override (char[,] visual, (int x, int y) position) move()
    {
        position.x = Math.Clamp(position.x + direction.x, 1, max.x);
        position.y = Math.Clamp(position.y + direction.y, 1, max.y);
        direction = (0, 0);
        return (visual, position);
    }
}
using System.Security.Cryptography;
using DisplayUtils;
using Protections;

namespace Entities;

public class Player : GenericEntity
{
    const int health = 50;


    private (int x, int y) direction;
    private readonly (int x, int y) max;

    private Protection protections;

    public Player((int x, int y) start, (int x, int y) max)
    {
        position = start;
        this.max = max;
        visual = new (char,(ConsoleColor background, ConsoleColor foreground))[1,1] {{('@',Display.colors["player"])}};
        protections = new Health(health);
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

    public override ((char,(ConsoleColor background, ConsoleColor foreground))[,] visual, (int x, int y) position) move()
    {
        position.x = Math.Clamp(position.x + direction.x, 1, max.x);
        position.y = Math.Clamp(position.y + direction.y, 1, max.y);
        direction = (0, 0);
        return (visual, position);
    }

    //Health management
    public void addProtection(Protection newP)
    {
        newP.nextProtection = protections;
        protections = newP;
    }
    public bool damagePlayer(int damage)
    {
        return protections.receiveDamage(damage);
    }
}
namespace Protections;

public class Health : Protection
{
    int health;
    public Health(int health)
    {
        this.health = health;
    }
    protected override int absorbDamage(int damage)
    {
        health -= damage;
        return health;
    }

    protected override bool deadProtection() =>
        health <= 0;
}
namespace Protections;

public abstract class Protection
{
    public Protection? nextProtection;

    public bool receiveDamage(int damage)
    {
        damage = absorbDamage(damage);
        if(deadProtection() && nextProtection == null)
            return false;
        if(deadProtection() && nextProtection != null)
            return nextProtection.receiveDamage(damage);
        return true;
    }
    protected abstract int absorbDamage(int damage);
    protected abstract bool deadProtection();
}
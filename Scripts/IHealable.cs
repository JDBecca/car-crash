namespace CarCrash;

public interface IHealable
{
    int CurrentHealth { get; }
    int MaxHealth { get; }
    void Heal(int healing);
}
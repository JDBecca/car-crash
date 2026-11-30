namespace CarCrash;

public interface ICarInputProvider
{
    void Update(double delta);

    float GetSteering();
    float GetThrottle();
}
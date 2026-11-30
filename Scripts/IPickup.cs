using Godot;

namespace CarCrash;

public interface IPickup
{
    void ApplyEffect(Node2D target);
}
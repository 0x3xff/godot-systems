using Godot;
using System;

public interface IProjectile
{
  Vector2 Velocity { get; set; }
  Action<Node2D, double> MoveStep { get; set; }

  public virtual void Setup(CastContext ctx){}
}

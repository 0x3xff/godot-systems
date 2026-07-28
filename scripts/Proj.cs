using Godot;
using System;
using System.Collections.Generic;

public partial class Proj : Area2D, IProjectile
{
  public Vector2 Velocity { get; set; } = Vector2.Zero;
  public Action<Node2D, double> MoveStep { get; set; } = DefaultMovement;

  public void Setup(CastContext ctx)
  {
    MoveStep.Invoke(this, 0);
  }

  private static void DefaultMovement(Node2D proj, double dt)
  {
    if (proj is IProjectile iproj)
    {
      GD.Print(proj);
    }
  }
}

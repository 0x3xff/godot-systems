using Godot;
using System;
using System.Collections.Generic;

public partial class FireballSpell : Spell
{
  public override void Evaluate(GunEngine evaluator)
  {
    GD.Print("It works");

    Node2D proj = new Proj();
    evaluator.SpawnProj(proj);
  }
}

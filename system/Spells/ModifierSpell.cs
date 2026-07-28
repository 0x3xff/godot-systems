using Godot;
using System;
using System.Collections.Generic;

public partial class ModifierSpell : Spell
{
  public ModifierSpell()
  {
    spellType = SpellType.Modifier;
  }

    public override void Evaluate(GunEngine evaluator)
    {
      GD.Print("Modifier spell invoked", spellType);
      evaluator.ctx.data["Hi"] = "Goodbye";

      Action<Node2D> modif = (Node2D proj) => {
        GD.Print("Aquired Projectile: ", proj);
      };

      evaluator.ctx.modifiers.Add(modif);

      GD.Print(evaluator.DrawAction(true));
    }
}

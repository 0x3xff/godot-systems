using Godot;
using System;

public partial class Testing : Node
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
    Spell fireball = new FireballSpell();
    Spell modifSpell = new ModifierSpell();
    CastContext ctx = new CastContext();
    GunEngine eng = new GunEngine([fireball, modifSpell], ctx);

    eng.Evaluate(1);
    GD.Print("------------");
    eng.Evaluate(1);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}

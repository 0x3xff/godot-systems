using Godot;
using System;
using System.Collections.Generic;

public partial class Spell : Resource
{
  // -------------------
  // -----| Enums |-----
  // -------------------
  public enum SpellType {
    Action, // What it does
    Modifier // What it might do
  }

  public enum SpellCategory {
    PlaceHolder // #TODO add categories   
  }

  // -----------------------
  // -----| Variables |-----
  // -----------------------
  
  public SpellType spellType;

  // ---------------------
  // -----| Methods |-----
  // ---------------------

  public virtual void Evaluate(GunEngine evaluator){}
}

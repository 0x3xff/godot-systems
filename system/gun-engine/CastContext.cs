using Godot;
using System;
using System.Collections.Generic;

public class CastContext
{

  public Node2D caster;
  public Dictionary<string, object> data;

  public Dictionary<string, object> carryForward;

  public List<Action<Node2D>> modifiers;

  public CastContext()
  {
    data = [];
    caster = null;
    carryForward = [];
    modifiers = [];
  }

  public CastContext Duplicate()
  {
    return new CastContext
    {
      caster = caster,
      data = new Dictionary<string, object>(data),
      carryForward = new Dictionary<string, object>(carryForward),
      modifiers = new List<Action<Node2D>>(modifiers)
    };
  }
}

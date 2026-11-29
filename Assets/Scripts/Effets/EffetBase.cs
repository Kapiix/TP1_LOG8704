using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public abstract class EffetBase
{
    [SerializeReference]
    public List<EffetBase> enfants = new();
}

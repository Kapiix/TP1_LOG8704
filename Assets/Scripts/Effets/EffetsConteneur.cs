using System.Collections.Generic;
using UnityEngine;

public class EffetsConteneur : MonoBehaviour
{
    [SerializeReference] public List<EffetBase> effets = new();
}

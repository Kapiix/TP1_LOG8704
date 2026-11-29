using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class QuiktProjTest : MonoBehaviour
{
    public ProjectileAction p;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current == null)
            return;
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            p.OnShoot(new OnShootStruct() { direction = this.transform.rotation, poisition = this.transform.position});
        }
        if (Keyboard.current.uKey.wasPressedThisFrame)
        {
            p.OnHit();
        }
    }
}

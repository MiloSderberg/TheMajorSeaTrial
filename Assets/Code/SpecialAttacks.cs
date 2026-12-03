using UnityEngine;
using UnityEngine.InputSystem;

public class SpecialAttacks : MonoBehaviour
{
    public Transform fireFrom;
    public float fireRate;
    float fireTimer;
    MissileSwarm ms;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ms = GetComponent<MissileSwarm>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnSpecialAttack(InputValue value)
    {
        if (value.isPressed)
        {
            ms.Fire();
        }
    }

    public virtual void Fire()
    {

    }
}

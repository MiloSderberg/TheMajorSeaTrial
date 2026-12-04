using UnityEngine;
using UnityEngine.InputSystem;

public class SpecialAttacks : MonoBehaviour
{
    public Transform fireFrom;
    [SerializeField] float fireRate;
    protected float fireTimer;

    // Update is called once per frame
    void Update()
    {
        if (fireTimer > 0)
        {
            fireTimer -= Time.deltaTime;
        }
    }

    void OnSpecialAttack(InputValue value)
    {
        if (value.isPressed && fireTimer <= 0)
        {
            Fire();
            fireTimer = fireRate;
        }
    }

    public virtual void Fire()
    {

    }
}

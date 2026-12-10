using UnityEngine;
using UnityEngine.InputSystem;

public class SpecialAttacks : MonoBehaviour
{
    public Transform fireFrom;
    [SerializeField] float fireRate;
    protected float fireTimer;
    [SerializeField] protected int ammount;
    protected GameObject[] enemies;

    // Update is called once per frame
    void Update()
    {
        if (fireTimer > 0)
        {
            fireTimer -= Time.deltaTime;
        }
    }
    protected void Refresh()
    {
        enemies = GameObject.FindGameObjectsWithTag("Hostile");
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

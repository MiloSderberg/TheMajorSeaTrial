using UnityEngine;


public class MissileSwarm : SpecialAttacks
{
    [SerializeField] GameObject missile;
    [SerializeField] int ammount;
    GameObject[] enemies;
    [SerializeField] float attackLength;
    float attackTimer;

    void Update()
    {
        Cancel();
        fireTimer -= Time.deltaTime;
    }

    void Refresh()
    {
        enemies = GameObject.FindGameObjectsWithTag("Hostile");
    }

    public override void Fire()
    {
        Refresh();
        InvokeRepeating(nameof(SpawnMissiles), 0, attackLength / ammount);
        attackTimer = attackLength;
    }

    void SpawnMissiles()
    {
        if (enemies.Length <= 0)
        {
            Refresh();
        }
        if (enemies.Length > 0)
        {
            GameObject e = enemies[enemies.Length - 1];
            if (e != null)
            {
                GameObject spawnedMissile = Instantiate(missile, fireFrom.transform.position, Quaternion.LookRotation(Vector3.forward, (fireFrom.transform.position - e.transform.position).normalized));
                Missile m = spawnedMissile.GetComponent<Missile>();
                m.target = e.transform;
                enemies = enemies[..^1];
            }
        }
    }
    void Cancel()
    {
        if (attackTimer > 0)
        {
            attackTimer -= Time.deltaTime;
        }
        else
        {
            CancelInvoke();
        }
    }
}

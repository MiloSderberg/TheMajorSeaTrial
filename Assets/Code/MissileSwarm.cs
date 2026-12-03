using UnityEngine;


public class MissileSwarm : SpecialAttacks
{
    [SerializeField] GameObject missile;
    [SerializeField] int ammount;
    GameObject[] enemies;
    [SerializeField] float attackLength;

    void Refresh()
    {
        enemies = GameObject.FindGameObjectsWithTag("Hostile");
    }

    public override void Fire()
    {
        Refresh();
        InvokeRepeating(nameof(SpawnMissiles), attackLength, attackLength / ammount);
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
            GameObject spawnedMissile = Instantiate(missile, fireFrom.transform.position, Quaternion.LookRotation(Vector3.forward, (transform.position - e.transform.position).normalized));
            Missile m = spawnedMissile.GetComponent<Missile>();
            m.target = e.transform;
            enemies = enemies[..^1];
        }
    }
}

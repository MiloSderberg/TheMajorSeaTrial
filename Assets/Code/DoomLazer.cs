using UnityEngine;

public class DoomLazer : SpecialAttacks
{
    [SerializeField] GameObject laser, hitEffect, preLaser;
    GameObject spawnedLaser, spawnedHitEffect;
    [SerializeField] float fireFor, beforeTime, speed, thickness;
    float forTimer;
    bool fireLaser;
    int rand;

    // Update is called once per frame
    void Update()
    {
        if (fireLaser)
        {
            FireLaser();
        }
        else
        {
            fireTimer -= Time.deltaTime;
        }
    }

    public override void Fire()
    {
        Refresh();
        PreFire();
        Invoke(nameof(LasOn), beforeTime);
    }

    void PreFire()
    {

    }

    void LasOn()
    {
        fireLaser = true;
        forTimer = fireFor;
        spawnedLaser = Instantiate(laser);
        spawnedHitEffect = Instantiate(hitEffect);
        spawnedHitEffect.transform.position = LasPointer(speed * 100000);
    }

    void LasOff()
    {
        fireLaser = false;
        Destroy(spawnedLaser);
        Destroy(spawnedHitEffect);
    }

    void FireLaser()
    {
        forTimer -= Time.deltaTime;
        Vector2 target = LasPointer(speed);

        if (target != Vector2.zero)
        {
            spawnedHitEffect.transform.position = target;
            spawnedLaser.transform.position = (spawnedHitEffect.transform.position + fireFrom.transform.position) / 2;
            spawnedLaser.transform.localScale = new Vector2(Vector2.Distance(spawnedHitEffect.transform.position, fireFrom.position), thickness);
            Vector2 dir = (spawnedHitEffect.transform.position - fireFrom.transform.position).normalized;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            spawnedLaser.transform.rotation = Quaternion.Euler(0, 0, angle);
            spawnedLaser.GetComponent<BoxCollider2D>().size = new Vector2(1, 1);
        }
        
        if (forTimer <= 0)
        {
            LasOff();
        }
    }

    Vector2 LasPointer(float s)
    {
        Vector2 target = GetTarget();
        if (target != Vector2.zero)
        {
            Vector2 t = Vector2.Lerp(spawnedHitEffect.transform.position, target, s * Time.deltaTime);
            return t;
        }
        return Vector2.zero;
    }

    Vector2 GetTarget()
    {
        Refresh();
        if (enemies == null || enemies.Length <= 0)
        {
            return Vector2.zero;
        }

        if (enemies.Length <= rand || enemies[rand] == null)
        {
            rand = Random.Range(0, enemies.Length);
        }
        return enemies[rand].transform.position;

    }
}

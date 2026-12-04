using UnityEngine;

public class Missile : MonoBehaviour
{
    [HideInInspector] public Transform target;
    [SerializeField] GameObject indicator;
    GameObject spawnedIndicator;
    [SerializeField] float acceleration;
    [SerializeField] float friction;
    [SerializeField] float turnRate;
    [SerializeField] float coneSize;
    float halfConeSize;
    bool isLocked;
    Rigidbody2D rb;

    [SerializeField] GameObject[] explosion;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spawnedIndicator = Instantiate(indicator, target.transform.position, target.transform.rotation);
        halfConeSize = coneSize / 2;
    }

    // Update is called once per frame
    void Update()
    {
        if (target != null)
        {
            Lock();
            Homing();
        }
        else
        {
            Destroy(spawnedIndicator);
        }
    }

    void Homing()
    {
        if (isLocked)
        {
            Vector2 dir = (transform.position - target.position).normalized;
            rb.linearVelocity -= acceleration * dir;
            rb.linearVelocity *= friction;

            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(Vector3.forward, dir), turnRate * Time.deltaTime);

            spawnedIndicator.SetActive(true);
            spawnedIndicator.transform.position = target.position;
        }
        else
        {
            spawnedIndicator.SetActive(false);
        }
        
        isLocked = false;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Hostile"))
        {
            Explode();
        }
    }

    void Lock()
    {
        Vector2 dir = target.position - transform.position;
        if (Vector2.Angle(-transform.up, dir) <= halfConeSize)
        {
            isLocked = true;
        }
    }

    void Explode()
    {
        foreach (GameObject e in explosion)
        {
            Instantiate(e, transform.position, transform.rotation);
        }
        Destroy(gameObject);
        Destroy(spawnedIndicator);
    }
}

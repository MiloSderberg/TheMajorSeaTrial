using UnityEngine;

public class Missile : MonoBehaviour
{
    [HideInInspector] public Transform target;
    [SerializeField] GameObject indicator;
    [SerializeField] float acceleration;
    [SerializeField] float friction;
    [SerializeField] float turnRate;
    [SerializeField] GameObject hitbox;
    bool isLocked;
    Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Instantiate(indicator, target.transform);
        GameObject h = Instantiate(hitbox, transform);
        h.GetComponent<ProxyExplosion>().target = target;
        h.GetComponent<ProxyExplosion>().parent = gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        Homing();
        hitbox.transform.position = transform.position;
    }

    void Homing()
    {
        if (isLocked)
        {
            Vector2 dir = (transform.position - target.position).normalized;
            rb.linearVelocity -= acceleration * dir;
            rb.linearVelocity *= friction;

            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(Vector3.forward, dir), turnRate * Time.deltaTime);

            indicator.SetActive(true);
            indicator.transform.position = target.position;
        }
        indicator.SetActive(false);
        isLocked = false;
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        Lock(collision);
    }

    void Lock(Collider2D col)
    {
        if (col.gameObject.transform == target)
        {
            isLocked = true;
        }
    }
}

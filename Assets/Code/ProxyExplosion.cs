using UnityEngine;

public class ProxyExplosion : MonoBehaviour
{
    [SerializeField] GameObject explosion;
    [SerializeField] float dist;
    public Transform target;

    // Update is called once per frame
    void Update()
    {
        if (Vector2.Distance(transform.position, target.position) <= dist)
        {
            Instantiate(explosion, transform);
            Destroy(gameObject);
        }
    }
}

using UnityEngine;

public class KillAfterX : MonoBehaviour
{
    public float time;
    float timer;

    private void Start()
    {
        timer = time;
    }
    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            Destroy(gameObject);
        }
    }
}

using UnityEngine;

public class Coin : MonoBehaviour
{
    public GameObject mesh;
    public Glow glow;

    float time;
    bool grabbed;

    void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();

        if (player != null && !grabbed)
        {
            player.CollectCoin();

            Audio.PlaySpatial("UI Cozy", "pop", transform.position);

            Destroy(mesh);
            glow.Collect();

            grabbed = true;
        }
    }

    void Update()
    {
        transform.Rotate(0, 2 * Mathf.Rad2Deg * Time.deltaTime, 0);
        transform.position += Vector3.up * Mathf.Cos(time * 5) * Time.deltaTime;

        time += Time.deltaTime;
    }
}
